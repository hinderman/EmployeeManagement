using EmployeeManagement.Application.Abstractions.Messaging;
using EmployeeManagement.Application.Abstractions.Persistence;
using MediatR;
using Microsoft.Extensions.Logging;

namespace EmployeeManagement.Application.Configuration.Behaviors
{
    public sealed class TransactionBehavior<TRequest, TResponse>(IUnitOfWork unitOfWork,
        ILogger<TransactionBehavior<TRequest, TResponse>> logger) : IPipelineBehavior<TRequest, TResponse> where TRequest : IRequest<TResponse>
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        private readonly ILogger<TransactionBehavior<TRequest, TResponse>> _logger = logger ?? throw new ArgumentNullException(nameof(logger));

        public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
        {
            if (request is not ICommand)
            {
                return await next();
            }

            var requestName = typeof(TRequest).Name;

            _logger.LogDebug("Inicio de transaccion para {RequestName}", requestName);

            try
            {
                var response = await _unitOfWork.ExecuteTransaction(action => next(), cancellationToken: cancellationToken);
                return response;
            }
            catch
            {
                throw;
            }
        }
    }
}
