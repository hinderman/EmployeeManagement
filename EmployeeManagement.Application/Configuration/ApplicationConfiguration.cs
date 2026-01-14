using EmployeeManagement.Application.Configuration.Behaviors;
using Microsoft.Extensions.DependencyInjection;

namespace EmployeeManagement.Application.Configuration
{
    public static class ApplicationConfiguration
    {
        public static IServiceCollection Application(this IServiceCollection serviceCollection)
        {
            serviceCollection.AddMediatR(configuration =>
            {
                configuration.RegisterServicesFromAssemblyContaining<AssemblyReference>();
                configuration.AddOpenBehavior(typeof(TransactionBehavior<,>));
            });

            return serviceCollection;
        }
    }
}
