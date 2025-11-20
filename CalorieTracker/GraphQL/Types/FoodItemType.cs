using CalorieTracker.GraphQL.Types;
using CalorieTracker.Models;
using CalorieTracker.Repositories;
using GraphQL.Types;

namespace CalorieTracker.Graphql.Types
{
    public class FoodItemType : ObjectGraphType<FoodItem>
    {
        public FoodItemType(INutritionsRepository nutritionsRepository)
        {
            Name = "FoodItemType";
            Field(f => f.Id);
            Field(f => f.Name);
            Field(f => f.UserId, nullable: true);
            Field(f => f.CreatedAt);
            Field(f => f.ExternalId, nullable: true);

            Field<NutritionsType>("nutritions").ResolveAsync(async context => await nutritionsRepository.GetByFoodItemIdAsync(context.Source.Id));
        }
    }
}
