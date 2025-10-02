using CalorieTracker.Models;
using GraphQL.Types;

namespace CalorieTracker.GraphQL.Types
{
    public class MealTypeType: ObjectGraphType<MealType>
    {
        public MealTypeType() 
        {
            Field(x => x.Id);
            Field(x => x.Name);
        }
    }
}
