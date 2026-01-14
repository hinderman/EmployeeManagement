using EmployeeManagement.Application.Common.Pagination;
using EmployeeManagement.Application.UsesCases.Employees.Dtos;
using ErrorOr;
using MediatR;

namespace EmployeeManagement.Application.UsesCases.Employees.Queries
{
    public sealed record Get(string? Search = null, int PageNumber = 1, int PageSize = 10) : IRequest<ErrorOr<Pagination<EmployeesDto>>>;
}
