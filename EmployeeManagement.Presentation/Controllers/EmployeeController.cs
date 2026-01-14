using EmployeeManagement.Application.Common.Pagination;
using EmployeeManagement.Application.UsesCases.Employees.Commands;
using EmployeeManagement.Application.UsesCases.Employees.Dtos;
using EmployeeManagement.Application.UsesCases.Employees.Queries;
using EmployeeManagement.Presentation.Common;
using ErrorOr;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagement.Presentation.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController(ISender sender) : ApiBaseController
    {
        private readonly ISender _sender = sender;

        [HttpGet]
        public async Task<IActionResult> Get([FromQuery] ParginationRequest pagination, CancellationToken cancellationToken = default)
        {
            Get request = new(pagination.Search, pagination.PageNumber, pagination.PageSize);

            ErrorOr<Pagination<EmployeesDto>> result = await _sender.Send(request, cancellationToken);
            return result.Match(success => Ok(success), errors => Problem(errors));
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById([FromRoute] Guid id, CancellationToken cancellationToken = default)
        {
            GetById request = new(id);

            ErrorOr<EmployeesDto> result = await _sender.Send(request, cancellationToken);
            return result.Match(success => Ok(success), errors => Problem(errors));
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete([FromRoute] Guid id, CancellationToken cancellationToken = default)
        {
            Delete request = new(id);

            ErrorOr<Unit> result = await _sender.Send(request, cancellationToken);
            return result.Match(success => Ok(success), errors => Problem(errors));
        }

        [HttpPatch("{id:guid}")]
        public async Task<IActionResult> Update([FromRoute] Guid id, [FromBody] EmployeeRequestUpdateDto employee, CancellationToken cancellationToken = default)
        {
            Update request = new(id, employee.FullName, employee.Salary);

            ErrorOr<Unit> result = await _sender.Send(request, cancellationToken);
            return result.Match(success => Ok(success), errors => Problem(errors));
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] EmployeesRequestDto employee, CancellationToken cancellationToken = default)
        {
            Create request = new(employee.DepartmentId, employee.JobTitleId, employee.FullName, employee.Salary, employee.HiredAt);

            ErrorOr<Unit> result = await _sender.Send(request, cancellationToken);
            return result.Match(success => Ok(success), errors => Problem(errors));
        }
    }
}
