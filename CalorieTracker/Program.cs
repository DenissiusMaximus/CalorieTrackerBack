using System.Data;
using CalorieTracker.Graphql;
using CalorieTracker.Graphql.Types;
using GraphQL;
using GraphQL.Types;
using Microsoft.Data.SqlClient;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddScoped<IDbConnection>(sp =>
    new SqlConnection(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<UserType>();
builder.Services.AddScoped<UserAuthType>();

builder.Services.AddScoped<JwtService>();

builder.Services.AddScoped<CalorieTrackerQuery>();

builder.Services.AddScoped<CalorieTrackerMutation>();

builder.Services.AddScoped<ISchema, CalorieTrackerSchema>(services => new CalorieTrackerSchema(services));

builder.Services.AddHttpContextAccessor();

builder.Services.AddGraphQL(b => b
    .AddSchema<CalorieTrackerSchema>()
    .AddSystemTextJson()
    .AddDataLoader()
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

app.UseAuthorization();

app.UseGraphQL();

app.UseGraphQLGraphiQL();
app.UseGraphQLAltair();

app.Run();
