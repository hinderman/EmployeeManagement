using EmployeeManagement.Application.Abstractions.Persistence;
using EmployeeManagement.Application.UsesCases.Employees.Dtos;
using ErrorOr;
using MediatR;

namespace EmployeeManagement.Application.UsesCases.Employees.Queries.Handlers
{
    internal class GetByIdHandler(IEmployeeRepository employeeRepository) : IRequestHandler<GetById, ErrorOr<EmployeesDto>>
    {
        private readonly IEmployeeRepository _employeeRepository = employeeRepository;

        async Task<ErrorOr<EmployeesDto>> IRequestHandler<GetById, ErrorOr<EmployeesDto>>.Handle(GetById request, CancellationToken cancellationToken)
        {
            EmployeesDto? employee = await _employeeRepository.GetByIdNoTracking(request.Id, cancellationToken);

            if (employee is null)
            {
                return Error.NotFound(code: "Employee.NotFound", description: "Elemento no encontrado");
            }

            return employee;
        }
    }
}
