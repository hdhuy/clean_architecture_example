namespace CA.Application.Abstractions.Data;

public interface ITransactionManager
{
    Task ExecuteInTransactionAsync(Func<CancellationToken, Task> operation, CancellationToken cancellationToken);
}
