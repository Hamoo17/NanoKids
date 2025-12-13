using NanoKids.Core.Interfaces;

namespace NanoKids.Application.Staff.Commands;

/// <summary>
/// Command to soft-delete a Staff member.
/// </summary>
public record DeleteStaffCommand(Guid Id);

/// <summary>
/// Handler for DeleteStaffCommand.
/// </summary>
public class DeleteStaffCommandHandler
{
    private readonly IStaffRepository _repository;

    public DeleteStaffCommandHandler(IStaffRepository repository)
    {
        _repository = repository;
    }

    public async Task<bool> Handle(
        DeleteStaffCommand command,
        CancellationToken cancellationToken = default)
    {
        return await _repository.DeleteAsync(command.Id, cancellationToken);
    }
}
