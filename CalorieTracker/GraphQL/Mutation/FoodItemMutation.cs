using CalorieTracker.Graphql.Types;
using CalorieTracker.GraphQL.Inputs;
using CalorieTracker.GraphQL.Types;
using CalorieTracker.Models;
using CalorieTracker.Repositories;
using GraphQL;
using GraphQL.Types;

namespace CalorieTracker.Graphql
{
    public class FoodItemMutation : ObjectGraphType
    {
        public FoodItemMutation(IFoodItemRepository foodItemRepository)
        {
            Field<FoodItemType>("createFoodItem")
                .Argument<NonNullGraphType<StringGraphType>>("name")
                .Argument<IntGraphType>("externalId")
                .ResolveAsync(async context =>
                {
                    string name = context.GetArgument<string>("name");
                    int userId = context.GetUserId();
                    int? externalId = context.GetArgument<int>("externalId");
                    return await foodItemRepository.CreateAsync(name, userId, externalId);
                });

            Field<FoodItemType>("updateFoodItem")
                .Argument<NonNullGraphType<FoodItemInputType>>("foodItem")
                .ResolveAsync(async context =>
                {
                    var foodItem = context.GetArgument<FoodItem>("foodItem");
                    return await foodItemRepository.UpdateAsync(foodItem);
                });

            Field<FoodItemType>("deleteFoodItem")
                .Argument<NonNullGraphType<IntGraphType>>("id")
                .ResolveAsync(async context =>
                {
                    int id = context.GetArgument<int>("id");
                    int userId = context.GetUserId();
                    return await foodItemRepository.DeleteAsync(id, userId);
                });
        }
    }
}
