using System.Reflection;
using Microsoft.EntityFrameworkCore;
using NutritionService.Comman.Behaviors;
using NutritionService.Data;
using NutritionService.Domain.Repositories;
using NutritionService.Features.CalorieTarget.Handlers;
using NutritionService.Options;
using NutritionService.Services.FitnessProfile;
using FitnessApp.Authentication;
using FluentValidation;
namespace NutritionService
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddNutritionServices(
            this IServiceCollection service,
            IConfiguration config)
        {
            service.AddScoped(
                typeof(IGenericRepository<>),
                typeof(GenericRepository<>));

            service.AddDbContext<NutritionDbContext>(opt =>
                opt.UseSqlServer(
                    config.GetConnectionString("DefaultConnection")));

            var assembly = Assembly.GetExecutingAssembly();
            service.AddMediatR(cfg =>
            {
                cfg.RegisterServicesFromAssembly(assembly);
                cfg.AddOpenBehavior(typeof(ValidationBehavior<,>));
            });

            service.AddValidatorsFromAssembly(assembly);

            service.Configure<CalorieTargetOptions>(
                config.GetSection(CalorieTargetOptions.SectionName));

            service.AddOptions<MealRecommendationOptions>()
                .Bind(config.GetSection(
                    MealRecommendationOptions.SectionName))
                .ValidateDataAnnotations()
                .ValidateOnStart();

            service.AddScoped<IUnitOfWork, UnitOfWork>();

            service.AddHttpContextAccessor();
            service.AddTransient<BearerTokenForwardingHandler>();
            var fitnessProfileBaseUrl =
            config["Services:FitnessProfileBaseUrl"]
            ?? throw new InvalidOperationException(
                "Services:FitnessProfileBaseUrl is " +
                "not configured.");
            service.AddAccessTokenAuthentication(config);
            service.AddHttpClient(
                GetUserTdeeQueryHandler.ClientName,
                client =>
                {
                    client.BaseAddress = new Uri(fitnessProfileBaseUrl);
                    client.Timeout = TimeSpan.FromSeconds(10);
                })
                .AddHttpMessageHandler<BearerTokenForwardingHandler>();

            return service;
        }
    }
}