using Microsoft.AspNetCore.Authentication.Cookies;

namespace FurnitureStoreBusinessCard.Extensions
{
    public static class AuthenticationExtensions
    {
        public static IServiceCollection AddFurnitureStoreAuthentication(
            this IServiceCollection services)
        {
            services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
                .AddCookie(options =>
                {
                    options.LoginPath = "/furniture-store/auth/login";
                    options.AccessDeniedPath = "/Auth/AccessDenied";
                    options.ExpireTimeSpan = TimeSpan.FromDays(7);
                    options.SlidingExpiration = true;
                    options.Cookie.HttpOnly = true;
                    options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
                    options.Cookie.SameSite = SameSiteMode.Strict;
                });

            services.AddAuthorization(options =>
            {
                options.AddPolicy("AdminOnly", policy =>
                    policy.RequireRole("admin"));

                options.AddPolicy("ManagerOnly", policy =>
                    policy.RequireRole("admin", "manager"));
            });

            return services;
        }
    }
}