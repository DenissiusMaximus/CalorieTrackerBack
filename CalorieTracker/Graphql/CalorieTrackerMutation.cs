using System.Data;
using CalorieTracker.Models;
using GraphQL.Types;

namespace CalorieTracker.Graphql;

public partial class CalorieTrackerMutation : ObjectGraphType<Object> 
{
    private readonly IDbConnection _db;
    private readonly JwtService _jwtService;
    
    public CalorieTrackerMutation(IDbConnection db, JwtService jwtService)
    {
        _db = db;
        _jwtService = jwtService;

        User();
    }
}