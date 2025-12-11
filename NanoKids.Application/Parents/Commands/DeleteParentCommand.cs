using NanoKids.Core.Interfaces;

namespace NanoKids.Application.Parents.Commands;

/// <summary>
/// Command to soft-delete a Parent.
/// </summary>
public record DeleteParentCommand(Guid Id);

/// <summary>
/// Handler for DeleteParentCommand.
/// </summary>
public class DeleteParentCommandHandler
{
    private readonly IParentRepository _repository;

    public DeleteParentCommandHandler(IParentRepository repository)
    {
        _repository = repository;
    }

    public async Task<bool> Handle(
        DeleteParentCommand command, 
        CancellationToken cancellationToken = default)
    {
        return await _repository.DeleteAsync(command.Id, cancellationToken);
    }
}
