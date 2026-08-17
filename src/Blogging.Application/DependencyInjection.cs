using Blogging.Application.Contracts;
using Blogging.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Blogging.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IPostService, PostService>();
        return services;
    }
}
