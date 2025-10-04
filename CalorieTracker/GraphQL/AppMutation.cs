using System.Data;
using CalorieTracker.GraphQL;
using CalorieTracker.Models;
using GraphQL.Types;

namespace CalorieTracker.Graphql;

public class AppMutation : ObjectGraphType<Object> 
{
    private readonly IDbConnection _db;
    private readonly JwtService _jwtService;
    
    public AppMutation(IDbConnection db, JwtService jwtService)
    {
        _db = db;
        _jwtService = jwtService;
        
        Field<UserMutation>("user").Resolve(context => new { _db, _jwtService });
        Field<MealEntryMutation>("mealEntry").Resolve(context => new { _db });
        Field<CalorieLimitMutation>("calorieLimit").Resolve(context => new { _db });
        Field<FoodItemMutation>("foodItem").Resolve(context => new { _db });
        Field<MealTypeMutation>("mealType").Resolve(context => new { _db });
        Field<NutrientMutation>("nutrient").Resolve(context => new { _db });
        Field<RecipeMutation>("recipe").Resolve(context => new { _db });
        
    }
}