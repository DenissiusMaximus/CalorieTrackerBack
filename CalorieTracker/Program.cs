using CalorieTracker.Graphql;
using CalorieTracker.Graphql.Types;
using GraphQL.Types;
using GraphQL;
using Microsoft.Data.SqlClient;
using System.Data;
using CalorieTracker.Repositories.Nutrition;
using CalorieTracker.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddScoped<IDbConnection>(sp =>
    new SqlConnection(builder.Configuration.GetConnectionString("DefaultConnection")));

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

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.UseGraphQL();

app.UseGraphQLGraphiQL();

app.Run();
