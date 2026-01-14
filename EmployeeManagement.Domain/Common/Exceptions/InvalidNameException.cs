namespace EmployeeManagement.Domain.Common.Exceptions
{

    internal sealed class InvalidNameException : DomainException
    {
        private InvalidNameException(string message) : base(message) { }

        internal static InvalidNameException Required(string propertyName) => new($"{propertyName} es requerido.");
        internal static InvalidNameException TooLong(string propertyName, int maxLength) => new($"{propertyName} debe ser <= {maxLength} caracteres.");
    }
}
