using NanoKids.Core.Interfaces;

namespace NanoKids.Application.StudentAttendance.Commands;

public record DeleteStudentAttendanceCommand(Guid Id);

public class DeleteStudentAttendanceCommandHandler
{
    private readonly IStudentAttendanceRepository _repository;

    public DeleteStudentAttendanceCommandHandler(IStudentAttendanceRepository repository)
    {
        _repository = repository;
    }

    public async Task<bool> Handle(
        DeleteStudentAttendanceCommand command, 
        CancellationToken cancellationToken = default)
    {
        return await _repository.DeleteAsync(command.Id, cancellationToken);
    }
}
