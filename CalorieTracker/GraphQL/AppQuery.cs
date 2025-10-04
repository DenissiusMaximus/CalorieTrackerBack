
using System.Data;
using CalorieTracker.GraphQL;
using GraphQL.Types;

namespace CalorieTracker.Graphql;

public class AppQuery : ObjectGraphType<Object> 
{
    private readonly IDbConnection _db;
    
    public AppQuery(IDbConnection db)
    {
        _db = db;
        Field<MealEntryQuery>("mealEntry").Resolve(context => new { _db });
        Field<CalorieLimitQuery>("calorieLimit").Resolve(context => new { _db });
        Field<MealTypeQuery>("mealType").Resolve(context => new { _db });
        Field<RecipeQuery>("recipe").Resolve(context => new { _db });
        
    }
}
