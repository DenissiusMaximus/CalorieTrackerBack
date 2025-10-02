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

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.UseGraphQL<ISchema>("/graphql");
app.UseGraphQLGraphiQL();


app.Run();
