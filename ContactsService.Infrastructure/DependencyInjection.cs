using ContactsService.Application.Abstractions.Persistence;
using ContactsService.Infrastructure.Persistence;
using ContactsService.Infrastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace ContactsService.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddDbContext<ContactsDbContext>(options =>
            options.UseInMemoryDatabase("ContactsDb"));

        services.AddScoped<IContactRepository, ContactRepository>();

        return services;
    }
}
