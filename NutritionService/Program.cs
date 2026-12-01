using NutritionService;
using NutritionService.Data;
using NutritionService.EndPoints;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddNutritionServices(
    builder.Configuration);

var app = builder.Build();

await app.InitializeDatabaseAsync();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();

app.MapNutritionPreferenceEndpoints();
app.MapCalorieTargetEndpoints();
app.MapMealEndpoints();
app.MapRecommendationEndpoints();

app.Run();