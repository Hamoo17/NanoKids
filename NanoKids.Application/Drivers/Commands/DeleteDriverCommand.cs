using NanoKids.Core.Interfaces;

namespace NanoKids.Application.Drivers.Commands;

/// <summary>
/// Command to soft-delete a Driver.
/// </summary>
public record DeleteDriverCommand(Guid Id);

/// <summary>
/// Handler for DeleteDriverCommand.
/// </summary>
public class DeleteDriverCommandHandler
{
    private readonly IDriverRepository _repository;

    public DeleteDriverCommandHandler(IDriverRepository repository)
    {
        _repository = repository;
    }

    public async Task<bool> Handle(
        DeleteDriverCommand command, 
        CancellationToken cancellationToken = default)
    {
        return await _repository.DeleteAsync(command.Id, cancellationToken);
    }
}
