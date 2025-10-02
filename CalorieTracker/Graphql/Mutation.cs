using System.Data;
using CalorieTracker.Models;
using GraphQL.Types;

namespace CalorieTracker.Graphql;

public class Mutation : ObjectGraphType<Object> 
{
    private readonly IDbConnection _db;
    private readonly JwtService _jwtService;
    
    public Mutation(IDbConnection db, JwtService jwtService)
    {
        _db = db;
        _jwtService = jwtService;
        
        Field<UserMutation>("user").Resolve(context => new { _db, _jwtService });
        Field<MealEntryMutation>("mealEntry").Resolve(context => new { _db });
        Field<CalorieLimitMutation>("calorieLimit").Resolve(context => new { _db });
    }
}