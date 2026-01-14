using EmployeeManagement.Application.Abstractions.Persistence;
using EmployeeManagement.Application.Common.Pagination;
using EmployeeManagement.Application.UsesCases.Employees.Dtos;
using ErrorOr;
using MediatR;

namespace EmployeeManagement.Application.UsesCases.Employees.Queries.Handlers
{
    internal class GetHandler(IEmployeeRepository employeeRepository) : IRequestHandler<Get, ErrorOr<Pagination<EmployeesDto>>>
    {
        private readonly IEmployeeRepository _employeeRepository = employeeRepository;

        async Task<ErrorOr<Pagination<EmployeesDto>>> IRequestHandler<Get, ErrorOr<Pagination<EmployeesDto>>>.Handle(Get request, CancellationToken cancellationToken)
        {
            Pagination<EmployeesDto> employees = await _employeeRepository.Get(request.Search, request.PageNumber, request.PageSize, cancellationToken);

            if (employees.Items.Count < 0)
            {
                return Error.NotFound(code: "Employee.NotFound", description: "Elemento no encontrado");
            }

            return employees;
        }
    }
}
