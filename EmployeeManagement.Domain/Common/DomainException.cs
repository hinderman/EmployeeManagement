namespace EmployeeManagement.Domain.Common
{
    internal abstract class DomainException(string message) : Exception(message)
    {
    }
}
