using CalorieTracker.Graphql;
using CalorieTracker.Graphql.Types;
using CalorieTracker.Repositories;
using GraphQL;
using GraphQL.Types;

namespace CalorieTracker.GraphQL.Query
{
    public class FoodItemQuery : ObjectGraphType
    {
        public FoodItemQuery(IFoodItemRepository foodItemRepository)
        {
            Field<FoodItemType>("getFoodItemById")
               .Argument<NonNullGraphType<IntGraphType>>("id")
               .ResolveAsync(async context =>
               {
                   int id = context.GetArgument<int>("id");
                   return await foodItemRepository.GetByIdAsync(id);
               });

            Field<ListGraphType<FoodItemType>>("getAllFoodItems")
                .ResolveAsync(async context =>
                {
                    int userId = context.GetUserId();
                    return await foodItemRepository.GetAllAsync(userId);
                });

            Field<ListGraphType<FoodItemType>>("getFoodItemByName")
               .Argument<StringGraphType>("foodName")
               .ResolveAsync(async context =>
               {
                   var foodName = context.GetArgument<string>("foodName");
                   int userId = context.GetUserId();
                   return await foodItemRepository.GetByNameAsync(foodName, userId);
               });
        }
    }
}
