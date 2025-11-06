using CalorieTracker.Graphql;
using CalorieTracker.Graphql.Types;
using CalorieTracker.GraphQL.Inputs;
using CalorieTracker.GraphQL.Types;
using CalorieTracker.Models;
using CalorieTracker.Repositories;
using GraphQL;
using GraphQL.Types;

namespace CalorieTracker.GraphQL.Query
{
    public class FoodItemFullQuery : ObjectGraphType
    {
        public FoodItemFullQuery(IFoodItemFullRepository foodItemRepository)
        {
            Field<ListGraphType<FoodItemFullType>>("searchFoodItemFullByName")
               .Argument<StringGraphType>("foodName")
               .ResolveAsync(async context =>
               {
                   var foodName = context.GetArgument<string>("foodName");
                   int userId = context.GetUserId();
                   return await foodItemRepository.GetFoodByNameAsync(foodName, userId);
               });
            Field<ListGraphType<FoodItemFullType>>("searchAllFoodItemFull")
               .ResolveAsync(async context =>
               {
                   int userId = context.GetUserId();
                   return await foodItemRepository.GetAllAsync(userId);
               });
        }
    }
}
