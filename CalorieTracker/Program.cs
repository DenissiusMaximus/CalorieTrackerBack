using CalorieTracker.Data;
using CalorieTracker.Graphql;
using CalorieTracker.Graphql.Types;
using CalorieTracker.Models;
using CalorieTracker.Repositories;
using CalorieTracker.Repositories.Nutrition;
using CalorieTracker.Services.FatSecretAPI;
using GraphQL;
using GraphQL.Types;
using GraphQLParser;
using Microsoft.Data.SqlClient;
using System.Data;


var builder = WebApplication.CreateBuilder(args);

builder.Services.AddHttpContextAccessor();

builder.Services.AddScoped<FatSecretTokenService>(sp =>
{
    var config = builder.Configuration;
    var clientId = config["FatSecret:ClientId"];
    var clientSecret = config["FatSecret:ClientSecret"];
    return new FatSecretTokenService(clientId!, clientSecret!);
});
builder.Services.AddScoped<FatSecretService>();

builder.Services.AddScoped<IDbConnection>(sp =>
    new SqlConnection(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddScoped<IDbConnectionFactory, SqlConnectionFactory>();
builder.Services.AddScoped<JwtService>();
builder.Services.AddSingleton<IGraphQLTextSerializer, GraphQL.SystemTextJson.GraphQLSerializer>();

builder.Services.AddScoped<AppQuery>();
builder.Services.AddScoped<AppMutation>();
builder.Services.AddScoped<AppSchema>();

builder.Services.AddScoped<IMealEntryFullRepository, MealEntryFullRepository>();
builder.Services.AddScoped<ICalorieLimitRepository, CalorieLimitRepository>();
builder.Services.AddScoped<IFoodEntryRepository, FoodEntryRepository>();
builder.Services.AddScoped<IFoodItemRepository, FoodItemRepository>();
builder.Services.AddScoped<IMealEntryRepository, MealEntryRepository>();
builder.Services.AddScoped<IMealTypeRepository, MealTypeRepository>();
builder.Services.AddScoped<INutritionRepository<Nutrient>, NutrientRepository>();
builder.Services.AddScoped<INutritionRepository<Calorie>, CalorieRepository>();
builder.Services.AddScoped<IRecipeRepository, RecipeRepository>();
builder.Services.AddScoped<INutritionsRepository, NutritionsRepository>();
builder.Services.AddScoped<IRecipeEntryRepository, RecipeEntryRepository>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IFoodItemFullRepository, FoodItemFullRepository>();
builder.Services.AddScoped<ITokenBlacklistRepository, TokenBlacklistRepository>();
builder.Services.AddScoped<IStatisticRepository, StatisticRepository>();

builder.Services.AddScoped<ISchema, AppSchema>(services => new AppSchema(services));

builder.Services.AddGraphQL(b => b
    .AddSchema<AppSchema>()
    .AddSystemTextJson()
    .AddDataLoader()
    .AddGraphTypes()
    .AddErrorInfoProvider(opt => opt.ExposeExceptionDetails = true)
    .AddUserContextBuilder(async sp =>
    {
        var requestServices = sp.RequestServices;

        var http = requestServices.GetRequiredService<IHttpContextAccessor>();
        
        var token = http.HttpContext.Items["JwtToken"] as string;
        
        var jwtService = requestServices.GetRequiredService<JwtService>();

        var userId = await jwtService.ValidateAccessToken(token);

        return new GraphqlUserContext
        {
            UserId = userId
        };
    }));

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.WithOrigins(builder.Configuration.GetSection("AllowedOrigins").Get<string[]>()!)
            .AllowAnyMethod()
            .AllowAnyHeader();
    });
});

// builder.WebHost.UseUrls("http://localhost:7032");

var app = builder.Build();

app.UseCors();


app.Use(async (context, next) =>
{
    var authHeader = context.Request.Headers["Authorization"];

    if (authHeader.Count > 1)
    {
        throw new UnauthorizedAccessException();
    }

    var authHeaderValue = authHeader.FirstOrDefault();

    if (!string.IsNullOrEmpty(authHeaderValue) && authHeaderValue.StartsWith("Bearer "))
    {
        var token = authHeaderValue.Substring("Bearer ".Length);
        context.Items["JwtToken"] = token;
    }

    await next();
});


// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseHsts();
}


app.UseHttpsRedirection();
app.UseRouting();

app.UseGraphQL();
app.UseGraphQLGraphiQL();
app.UseGraphQLAltair();


app.Run();