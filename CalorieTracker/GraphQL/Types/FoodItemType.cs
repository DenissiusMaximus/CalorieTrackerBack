using CalorieTracker.Models;
using GraphQL.Types;

namespace CalorieTracker.Graphql.Types
{
    public class FoodItemType : ObjectGraphType<FoodItem>
    {
        public FoodItemType()
        {
            Name = "FoodItemType";
            Field(f => f.Id);
            Field(f => f.Name);
            Field(f => f.UserId, nullable: true);
            Field(f => f.CreatedAt);
            Field(f => f.ExternalId, nullable: true);
        }
    }
}
