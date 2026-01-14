namespace EmployeeManagement.Domain.Common.Exceptions
{
    internal sealed class InvalidAmountException(string message) : DomainException(message)
    {
        internal static InvalidAmountException MustBeGreaterThanZero(decimal amount) => new($"El valor {amount} debe ser mayor que 0.");
        internal static InvalidAmountException Required(string propertyName) => new($"{propertyName} es requerido.");
    }
}
