using NanoKids.Core.Interfaces;

namespace NanoKids.Application.Students.Commands;

/// <summary>
/// Command to soft-delete a Student.
/// </summary>
public record DeleteStudentCommand(Guid Id);

/// <summary>
/// Handler for DeleteStudentCommand.
/// </summary>
public class DeleteStudentCommandHandler
{
    private readonly IStudentRepository _repository;

    public DeleteStudentCommandHandler(IStudentRepository repository)
    {
        _repository = repository;
    }

    public async Task<bool> Handle(
        DeleteStudentCommand command, 
        CancellationToken cancellationToken = default)
    {
        return await _repository.DeleteAsync(command.Id, cancellationToken);
    }
}
