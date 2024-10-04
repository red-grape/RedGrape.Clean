using RedGrape.Application.ProjectName;
using RedGrape.Application.ProjectName.Ports.Driving;
using RedGrape.Application.ProjectName.Services;
using RedGrape.DB.ProjectName.Adapters;
using RedGrape.Domain.ProjectName.Ports.Driven.DB.Repo;
using RedGrape.Domain.ProjectName.Ports.Driven.DB.Utils;

namespace RedGrape.Rest.Configuration
{
    public static class UserServiceConfiguration
    {
        public static IServiceCollection AddApplicationsServices(this IServiceCollection services)
        {
            services.AddTransient<IUserService, UserService>();
            services.AddTransient<ICommonDataService, CommonDataService>();
            services.AddTransient<ICommonDataRepo, CommonDataRepo>();
            services.AddScoped<IUnitOfWork, UnitOfWork>();
            services.AddTransient<GlobalExeptionHandlingMiddleware>();
            return services;
        }

    }

    
}
