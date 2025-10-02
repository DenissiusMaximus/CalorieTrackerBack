using System.Data;
using GraphQL.Types;

namespace CalorieTracker.Graphql;

public class Query : ObjectGraphType<Object> 
{
    private readonly IDbConnection _db;
    
    public Query(IDbConnection db)
    {
        _db = db;
        Field<MealEntryMutation>("mealEntry").Resolve(context => new { _db });
        Field<CalorieLimitMutation>("calorieLimit").Resolve(context => new { _db });
    }
    
}

