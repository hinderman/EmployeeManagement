namespace EmployeeManagement.Application.Common.Pagination
{
    public sealed record ParginationRequest(string? Search = null, int PageNumber = 1, int PageSize = 10);
}
