using EmployeeManagement.Application.UsesCases.Employees.Dtos;
using ErrorOr;
using MediatR;

namespace EmployeeManagement.Application.UsesCases.Employees.Queries
{
    public sealed record GetById(Guid Id) : IRequest<ErrorOr<EmployeesDto>>;
}
