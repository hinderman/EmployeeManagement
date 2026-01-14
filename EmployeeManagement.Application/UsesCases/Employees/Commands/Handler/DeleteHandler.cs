using EmployeeManagement.Application.Abstractions.Persistence;
using EmployeeManagement.Domain.Entities;
using ErrorOr;
using MediatR;

namespace EmployeeManagement.Application.UsesCases.Employees.Commands.Handler
{
    internal class DeleteHandler(IEmployeeRepository employeeRepository) : IRequestHandler<Delete, ErrorOr<Unit>>
    {
        private readonly IEmployeeRepository _employeeRepository = employeeRepository;

        async Task<ErrorOr<Unit>> IRequestHandler<Delete, ErrorOr<Unit>>.Handle(Delete request, CancellationToken cancellationToken)
        {
            Employee? employee = await _employeeRepository.GetByIdTracking(request.Id, cancellationToken);

            if (employee == null)
            {
                return Error.NotFound(code: "Employee.NotFound", description: "Elemento no encontrado");
            }

            _employeeRepository.Delete(employee);

            return Unit.Value;
        }
    }
}
