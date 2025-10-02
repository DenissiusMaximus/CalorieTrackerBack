using CalorieTracker.GraphQL;
using CalorieTracker.Repositories;
using CalorieTracker.Services;
using GraphQL;
using GraphQL.Server.Transports.AspNetCore;
using GraphQL.Types;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Data.SqlClient;
using Microsoft.IdentityModel.Tokens;
using System.Data;
using System.Text;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddHttpContextAccessor();

builder.Services.AddScoped<IDbConnection>(sp =>
    new SqlConnection(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddScoped<UserRepository>();
builder.Services.AddScoped<MealTypeRepository>();
builder.Services.AddScoped<RecipeRepository>();
builder.Services.AddScoped<JwtService>();
//builder.Services.AddScoped<ISchema, MealTypeSchema>();
builder.Services.AddScoped<ISchema, RecipeSchema>();
builder.Services.AddSingleton<IGraphQLTextSerializer, GraphQL.SystemTextJson.GraphQLSerializer>();
builder.Services.AddAuthorization();


builder.Services.AddGraphQL(builder => builder
    .AddSystemTextJson()
    .AddSchema<RecipeSchema>()
    .AddGraphTypes()
 );

builder.Services.AddScoped<UserType>();
builder.Services.AddScoped<UserAuthType>();

builder.Services.AddScoped<JwtService>();

builder.Services.AddScoped<Query>();

builder.Services.AddScoped<Mutation>();

builder.Services.AddScoped<ISchema, Schema>(services => new Schema(services));

builder.Services.AddHttpContextAccessor();

builder.Services.AddGraphQL(b => b
    .AddSchema<Schema>()
    .AddSystemTextJson()
    .AddDataLoader()
    .AddGraphTypes()
    .AddUserContextBuilder(sp =>
    {
        var requestServices = sp.RequestServices;
        
        var http = requestServices.GetRequiredService<IHttpContextAccessor>();
        var token = http.HttpContext.Items["JwtToken"] as string;
        
        var jwtService = requestServices.GetRequiredService<JwtService>();

        var userId = jwtService.ValidateToken(token);

        return new GraphqlUserContext
        {
            UserId = userId
        };
    }));


builder.Services.AddScoped<CalorieType>();
builder.Services.AddScoped<NutrientType>();
builder.Services.AddScoped<FoodItemType>();
builder.Services.AddScoped<FoodItemInputType>();
builder.Services.AddScoped<CalorieInputType>();
builder.Services.AddScoped<NutrientInputType>();
builder.Services.AddScoped<CalorieRepository>();
builder.Services.AddScoped<NutrientRepository>();
builder.Services.AddScoped<FoodItemRepository>();
builder.Services.AddScoped<Query>();

builder.Services.AddScoped<FoodItemMutation>();

builder.Services.AddScoped<ISchema, CalorieTrackerSchema>(services => new CalorieTrackerSchema(services));

builder.Services.AddAuthorizationBuilder()
    .AddPolicy("NoCSRF", policy => policy.RequireClaim("NoCSRF"));

builder.Services.AddGraphQL(b => b
    .AddSchema<CalorieTrackerSchema>()
    .AddSystemTextJson()
    .AddDataLoader()
    );

builder.Services.AddHttpContextAccessor();

var app = builder.Build();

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

app.UseAuthentication();
app.UseAuthorization();

app.UseGraphQL();
app.UseGraphQLGraphiQL();

app.Run();
