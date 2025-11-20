using CalorieTracker.GraphQL.Types;
using CalorieTracker.Models;
using CalorieTracker.Repositories;
using GraphQL;
using GraphQL.DataLoader;
using GraphQL.Types;

namespace CalorieTracker.Graphql.Types
{
    public class FoodItemType : ObjectGraphType<FoodItem>
    {
        public FoodItemType(IDataLoaderContextAccessor accessor, INutritionsRepository nutritionsRepository)
        {
            Name = "FoodItemType";
            Field(f => f.Id);
            Field(f => f.Name);
            Field(f => f.UserId, nullable: true);
            Field(f => f.CreatedAt);
            Field(f => f.ExternalId, nullable: true);

            Field<NutritionsType, Nutritions>("nutritions").ResolveAsync(context =>
            {
                var loader = accessor.Context.GetOrAddBatchLoader<int, Nutritions>(
                    "GetNutrtionsByFoodItemIds",
                    (ids, ct) => nutritionsRepository.GetByFoodItemIdsAsync(ids, ct)
                );

                return loader.LoadAsync(context.Source.Id);
            });
        }
    }
}
