namespace EmployeeManagement.Application.Abstractions.Persistence
{
    public interface IUnitOfWork
    {
        Task<TResult> ExecuteTransaction<TResult>(Func<CancellationToken, Task<TResult>> action, CancellationToken cancellationToken);
    }
}
