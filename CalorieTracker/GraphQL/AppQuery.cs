
using System.Data;
using CalorieTracker.GraphQL;
using GraphQL.Types;

namespace CalorieTracker.Graphql;

public class AppQuery : ObjectGraphType<Object> 
{
    public AppQuery(IServiceProvider sp)
    {
        Field<MealEntryQuery>("mealEntry").Resolve(context => new { sp });
        Field<CalorieLimitQuery>("calorieLimit").Resolve(context => new { sp });
        Field<MealTypeQuery>("mealType").Resolve(context => new { sp });
        Field<RecipeQuery>("recipe").Resolve(context => new { sp });
        
    }
}
