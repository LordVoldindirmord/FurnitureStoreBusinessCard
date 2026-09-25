using FurnitureStoreBusinessCard.DAL.Context;
using FurnitureStoreBusinessCard.DAL.Interfaces;
using FurnitureStoreBusinessCard.DAL.Repositories;
using FurnitureStoreBusinessCard.Service.Implementations;
using FurnitureStoreBusinessCard.Service.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace FurnitureStoreBusinessCard.Extensions
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddFurnitureStoreServices(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            AddDbContext(services, configuration);
            AddRepositories(services);
            AddServices(services);
            return services;
        }

        private static void AddDbContext(IServiceCollection services, IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found");

            services.AddDbContext<FurnitureDbContext>(options =>
                options.UseNpgsql(connectionString));
        }

        private static void AddRepositories(IServiceCollection services)
        {
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<IUserTokenRepository, UserTokenRepository>();
            services.AddScoped<ICategoryRepository, CategoryRepository>();
            services.AddScoped<IProjectRepository, ProjectRepository>();
            services.AddScoped<IProjectImageRepository, ProjectImageRepository>();
            services.AddScoped<IConsultationRequestRepository, ConsultationRequestRepository>();
        }

        private static void AddServices(IServiceCollection services)
        {
            services.AddScoped<IEmailService, EmailService>();
            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<ICategoryService, CategoryService>();
            services.AddScoped<IProjectService, ProjectService>();
            services.AddScoped<IConsultationService, ConsultationService>();
            services.AddScoped<IProjectImageService>(sp => sp.GetRequiredService<ProjectImageService>());
            services.AddScoped<ProjectImageService>();
        }
    }
}
