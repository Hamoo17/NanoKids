using NanoKids.Core.Interfaces;

namespace NanoKids.Application.Levels.Commands;

public record DeleteLevelCommand(Guid Id);

public class DeleteLevelCommandHandler
{
    private readonly ILevelRepository _repository;

    public DeleteLevelCommandHandler(ILevelRepository repository)
    {
        _repository = repository;
    }

    public async Task<bool> Handle(
        DeleteLevelCommand command, 
        CancellationToken cancellationToken = default)
    {
        return await _repository.DeleteAsync(command.Id, cancellationToken);
    }
}
