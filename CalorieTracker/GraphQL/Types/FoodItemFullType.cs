using CalorieTracker.Graphql.Types;
using CalorieTracker.Models;
using GraphQL.Types;

namespace CalorieTracker.GraphQL.Types
{
    public class FoodItemFullType : ObjectGraphType<FoodItemFullResult>
    {
        public FoodItemFullType()
        {
            Name = "FoodItemFullType";
            Field<FoodItemType>("foodItem");
            Field<CalorieType>("calorie");
            Field<NutrientType>("nutrient");
        }
    }
}
