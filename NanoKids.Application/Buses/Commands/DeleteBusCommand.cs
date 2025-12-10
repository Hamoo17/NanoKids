using NanoKids.Core.Interfaces;

namespace NanoKids.Application.Buses.Commands;

/// <summary>
/// Command to soft-delete a Bus.
/// </summary>
public record DeleteBusCommand(Guid Id);

/// <summary>
/// Handler for DeleteBusCommand.
/// </summary>
public class DeleteBusCommandHandler
{
    private readonly IBusRepository _repository;

    public DeleteBusCommandHandler(IBusRepository repository)
    {
        _repository = repository;
    }

    public async Task<bool> Handle(
        DeleteBusCommand command, 
        CancellationToken cancellationToken = default)
    {
        return await _repository.DeleteAsync(command.Id, cancellationToken);
    }
}
