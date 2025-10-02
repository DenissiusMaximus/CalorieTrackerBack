using CalorieTracker.Models;
using GraphQL.Types;

namespace CalorieTracker.Graphql.Types;

public class CalorieLimitType : ObjectGraphType<CalorieLimit>
{
    public CalorieLimitType()
    {
        Field(x => x.Id);
        Field(x => x.Calorie);
        Field(x => x.CreatedAt);
        
    }
}