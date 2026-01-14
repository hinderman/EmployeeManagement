using EmployeeManagement.Application.Abstractions.Persistence;
using EmployeeManagement.Domain.Entities;
using EmployeeManagement.Domain.ValueObjects;
using ErrorOr;
using MediatR;

namespace EmployeeManagement.Application.UsesCases.Employees.Commands.Handler
{
    internal class UpdateHandler(IEmployeeRepository employeeRepository) : IRequestHandler<Update, ErrorOr<Unit>>
    {
        private readonly IEmployeeRepository _employeeRepository = employeeRepository;

        public async Task<ErrorOr<Unit>> Handle(Update request, CancellationToken cancellationToken)
        {
            Employee? employee = await _employeeRepository.GetByIdTracking(request.Id, cancellationToken);

            if (employee == null)
            {
                return Error.NotFound(code: "Employee.NotFound", description: "Elemento no encontrado");
            }

            employee.Update(request.FullName, Money.Create(request.Salary));

            _employeeRepository.Update(employee);

            return Unit.Value;
        }
    }
}
