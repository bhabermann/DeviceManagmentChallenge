namespace DeviceManagementChallenge.Application.Abstractions.CQRS;

public interface ICommandHandler<in TCommand, TResult>
{
    Task<TResult> Handle(TCommand command, CancellationToken cancellationToken);
}
