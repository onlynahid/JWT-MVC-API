using Microsoft.Extensions.DependencyInjection;
using Pb305OnionArchProductDemo.Application.Interfaces;
using Pb305OnionArchProductDemo.Application.Services;
using Pb305OnionArchTagDemo.Application.Interfaces;
using Pb305OnionArchTagDemo.Application.Services;

namespace Pb305OnionArchProductDemo.Application;

public static class ApplicationServiceRegistration
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddScoped<IProductService, ProductService>();
        services.AddScoped<ICategoryService, CategoryService>();
        services.AddScoped<ITagService, TagService>();
        
        return services;
    }
}
