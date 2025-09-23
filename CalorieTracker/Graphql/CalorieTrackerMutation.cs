using System.Data;
using CalorieTracker.Models;
using GraphQL.Types;

namespace CalorieTracker.Graphql;

public partial class CalorieTrackerMutation : ObjectGraphType<Object> 
{
    private readonly IDbConnection _db;
    private readonly JwtService _jwtService;
    private readonly IHttpContextAccessor _httpContextAccessor;
    
    public CalorieTrackerMutation(IDbConnection db, JwtService jwtService, IHttpContextAccessor httpContextAccessor)
    {
        _db = db;
        _jwtService = jwtService;
        _httpContextAccessor = httpContextAccessor;

        User();
    }
}