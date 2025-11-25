using CalorieTracker.Graphql;
using CalorieTracker.Graphql.Types;
using CalorieTracker.GraphQL.Inputs;
using CalorieTracker.GraphQL.Types;
using CalorieTracker.Models;
using CalorieTracker.Repositories;
using GraphQL;
using GraphQL.Types;

namespace CalorieTracker.GraphQL.Mutation
{
    public class FoodItemFullMutation : ObjectGraphType
    {
        public FoodItemFullMutation(IFoodItemFullRepository foodItemFullRepository)
        {
            Field<FoodItemFullType>("createFoodItemFull")
               .Argument<NonNullGraphType<FoodItemFullInputType>>("foodItemFull")
               .ResolveAsync(async context =>
               {
                   var foodItemFull = context.GetArgument<FoodItemFull>("foodItemFull");
                   int userId = context.GetUserId();
                   foodItemFull.UserId = userId;

                   return await foodItemFullRepository.CreateAsync(foodItemFull);
               });

            Field<FoodItemFullType>("deleteFoodItemFull")
               .Argument<NonNullGraphType<IntGraphType>>("foodItemId")
               .ResolveAsync(async context =>
               {
                   var foodItemId = context.GetArgument<int>("foodItemId");
                   int userId = context.GetUserId();

                   return await foodItemFullRepository.DeleteAsync(userId, foodItemId);
               });
        }
    }
}
