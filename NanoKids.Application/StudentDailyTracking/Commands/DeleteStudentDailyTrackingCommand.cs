using NanoKids.Core.Interfaces;

namespace NanoKids.Application.StudentDailyTracking.Commands;

public record DeleteStudentDailyTrackingCommand(Guid Id);

public class DeleteStudentDailyTrackingCommandHandler
{
    private readonly IStudentDailyTrackingRepository _repository;

    public DeleteStudentDailyTrackingCommandHandler(IStudentDailyTrackingRepository repository)
    {
        _repository = repository;
    }

    public async Task<bool> Handle(
        DeleteStudentDailyTrackingCommand command,
        CancellationToken cancellationToken = default)
    {
        return await _repository.DeleteAsync(command.Id, cancellationToken);
    }
}
