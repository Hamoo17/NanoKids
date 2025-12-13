using NanoKids.Core.Interfaces;

namespace NanoKids.Application.Roles.Commands;

/// <summary>
/// Command to soft-delete a Role.
/// </summary>
public record DeleteRoleCommand(Guid Id);

/// <summary>
/// Handler for DeleteRoleCommand.
/// </summary>
public class DeleteRoleCommandHandler
{
    private readonly IRoleRepository _repository;

    public DeleteRoleCommandHandler(IRoleRepository repository)
    {
        _repository = repository;
    }

    public async Task<bool> Handle(
        DeleteRoleCommand command,
        CancellationToken cancellationToken = default)
    {
        return await _repository.DeleteAsync(command.Id, cancellationToken);
    }
}
