using FluentValidation;
using NanoKids.Application.Branches.DTOs;
using NanoKids.Application.Common.Models;
using NanoKids.Core.Entities;
using NanoKids.Core.Interfaces;
using NanoKids.Core.Resources;

namespace NanoKids.Application.Branches.Commands;

public class CreateBranchCommand
{
    public required CreateBranchDto Data { get; set; }
}

public class CreateBranchCommandHandler
{
    private readonly IBranchRepository _branchRepository;
    private readonly ITenantSettingsRepository _settingsRepository;
    private readonly IValidator<CreateBranchDto> _validator;

    public CreateBranchCommandHandler(
        IBranchRepository branchRepository,
        ITenantSettingsRepository settingsRepository,
        IValidator<CreateBranchDto> validator)
    {
        _branchRepository = branchRepository;
        _settingsRepository = settingsRepository;
        _validator = validator;
    }

    public async Task<Result<BranchDto>> Handle(CreateBranchCommand command)
    {
        // Validate input
        var validationResult = await _validator.ValidateAsync(command.Data);
        if (!validationResult.IsValid)
        {
            var errors = validationResult.Errors.Select(e => e.ErrorMessage).ToList();
            return Result<BranchDto>.FailValidation(errors);
        }

        // Check branch limit (counts all branches regardless of status)
        var settings = await _settingsRepository.GetSettingsAsync();
        if (settings != null && settings.BranchLimit > 0)
        {
            var currentCount = await _branchRepository.GetActiveBranchCountAsync();
            if (currentCount >= settings.BranchLimit)
            {
                var message = LocalizationService.GetMessage(MessageKeys.BranchLimitReached, null, settings.BranchLimit);
                return Result<BranchDto>.Fail(message);
            }
        }

        var branch = new Branch
        {
            Id = Guid.NewGuid(),
            Name = command.Data.Name,
            Address = command.Data.Address,
            Phone = command.Data.Phone,
            Email = command.Data.Email,
            IsActive = command.Data.IsActive,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        await _branchRepository.AddAsync(branch);

        var dto = new BranchDto(
            branch.Id,
            branch.Name,
            branch.Address,
            branch.Phone,
            branch.Email,
            branch.IsActive,
            branch.CreatedAt
        );

        return Result<BranchDto>.Ok(dto);
    }
}

public class UpdateBranchCommand
{
    public required Guid Id { get; set; }
    public required UpdateBranchDto Data { get; set; }
}

public class UpdateBranchCommandHandler
{
    private readonly IBranchRepository _branchRepository;
    private readonly IValidator<UpdateBranchDto> _validator;

    public UpdateBranchCommandHandler(
        IBranchRepository branchRepository,
        IValidator<UpdateBranchDto> validator)
    {
        _branchRepository = branchRepository;
        _validator = validator;
    }

    public async Task<Result<BranchDto>> Handle(UpdateBranchCommand command)
    {
        // Validate input
        var validationResult = await _validator.ValidateAsync(command.Data);
        if (!validationResult.IsValid)
        {
            var errors = validationResult.Errors.Select(e => e.ErrorMessage).ToList();
            return Result<BranchDto>.FailValidation(errors);
        }

        var branch = await _branchRepository.GetByIdAsync(command.Id);
        if (branch == null)
        {
            return Result<BranchDto>.Fail("Branch not found");
        }

        branch.Name = command.Data.Name;
        branch.Address = command.Data.Address;
        branch.Phone = command.Data.Phone;
        branch.Email = command.Data.Email;
        branch.IsActive = command.Data.IsActive;
        branch.UpdatedAt = DateTime.UtcNow;

        await _branchRepository.UpdateAsync(branch);

        var dto = new BranchDto(
            branch.Id,
            branch.Name,
            branch.Address,
            branch.Phone,
            branch.Email,
            branch.IsActive,
            branch.CreatedAt
        );

        return Result<BranchDto>.Ok(dto);
    }
}

public class DeleteBranchCommand
{
    public required Guid Id { get; set; }
}

public class DeleteBranchCommandHandler
{
    private readonly IBranchRepository _branchRepository;

    public DeleteBranchCommandHandler(IBranchRepository branchRepository)
    {
        _branchRepository = branchRepository;
    }

    public async Task<Result<bool>> Handle(DeleteBranchCommand command)
    {
        var branch = await _branchRepository.GetByIdAsync(command.Id);
        if (branch == null)
        {
            return Result<bool>.Fail("Branch not found");
        }

        // Check if branch has associated data
        var canDelete = await _branchRepository.CanDeleteBranchAsync(command.Id);
        if (!canDelete)
        {
            return Result<bool>.Fail("Cannot delete branch with existing students, classes, or assigned users. Please reassign or remove them first.");
        }

        await _branchRepository.DeleteAsync(branch);
        return Result<bool>.Ok(true);
    }
}
