using EmployeeManagement.Application.Abstractions.Persistence;
using EmployeeManagement.Domain.Entities;
using EmployeeManagement.Domain.ValueObjects;
using ErrorOr;
using MediatR;

namespace EmployeeManagement.Application.UsesCases.Employees.Commands.Handler
{
    internal class CreateHandler(IEmployeeRepository employeeRepository) : IRequestHandler<Create, ErrorOr<Unit>>
    {
        private readonly IEmployeeRepository _employeeRepository = employeeRepository;

        public async Task<ErrorOr<Unit>> Handle(Create request, CancellationToken cancellationToken)
        {
            Employee employee = Employee.Create(request.DepartmentId, request.JobTitleId, request.FullName,
                Money.Create(request.Salary), request.HiredAt);

            await _employeeRepository.Create(employee, cancellationToken);

            return Unit.Value;
        }
    }
}
