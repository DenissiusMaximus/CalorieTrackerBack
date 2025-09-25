using CalorieTracker.Models;
using GraphQL.Types;

namespace CalorieTracker.Graphql.Types
{
    public class NutrientType : ObjectGraphType<Nutrient>
    {
        public NutrientType()
        {
            Name = "NutrientType";
            Field(n => n.Id);
            Field(n => n.Fat);
            Field(n => n.Protein);
            Field(n => n.Carbohydrates);
            Field(n => n.FoodItemId);
        }
    }
}
