namespace DeviceManagementChallenge.Application.Abstractions.CQRS;

public interface IQueryHandler<in TQuery, TResult>
{
    Task<TResult> Handle(TQuery query, CancellationToken cancellationToken);
}
