using NanoKids.Core.Interfaces;

namespace NanoKids.Application.Classes.Commands;

/// <summary>
/// Command to soft delete a class.
/// </summary>
public record DeleteClassCommand(Guid Id);

public class DeleteClassCommandHandler
{
    private readonly IClassRepository _repository;

    public DeleteClassCommandHandler(IClassRepository repository)
    {
        _repository = repository;
    }

    public async Task<bool> Handle(DeleteClassCommand command, CancellationToken cancellationToken = default)
    {
        return await _repository.DeleteAsync(command.Id, cancellationToken);
    }
}
