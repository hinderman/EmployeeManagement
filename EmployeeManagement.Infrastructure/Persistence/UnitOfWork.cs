using EmployeeManagement.Application.Abstractions.Persistence;
using EmployeeManagement.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.Logging;

namespace EmployeeManagement.Infrastructure.Persistence
{
    internal sealed class UnitOfWork(DatabaseContext context, ILogger<UnitOfWork> logger) : IUnitOfWork
    {
        private readonly DatabaseContext _context = context ?? throw new ArgumentNullException(nameof(context));
        private readonly ILogger<UnitOfWork> _logger = logger ?? throw new ArgumentNullException(nameof(logger));

        public Task<TResult> ExecuteTransaction<TResult>(Func<CancellationToken, Task<TResult>> action, CancellationToken cancellationToken)
        {
            ArgumentNullException.ThrowIfNull(action);

            var strategy = _context.Database.CreateExecutionStrategy();

            return strategy.ExecuteAsync(async () =>
            {
                if (_context.Database.CurrentTransaction is not null)
                {
                    _logger.LogDebug($"Transacción existente.");
                    return await action(cancellationToken);
                }

                await using IDbContextTransaction? transaction = await _context.Database.BeginTransactionAsync(cancellationToken);

                _logger.LogDebug($"Inicio de la transaction.");

                try
                {
                    var result = await action(cancellationToken);

                    await _context.SaveChangesAsync(cancellationToken);

                    await transaction.CommitAsync(cancellationToken);

                    _logger.LogDebug($"Commit de la transaction.");

                    return result;
                }
                catch (Exception ex)
                {
                    try
                    {
                        await transaction.RollbackAsync(cancellationToken);
                    }
                    catch (Exception rollbackEx)
                    {
                        _logger.LogError(rollbackEx, "Rollback fallido");
                    }

                    _logger.LogError(ex, "Rollback de la Transacción.");
                    throw;
                }
            });
        }
    }
}
