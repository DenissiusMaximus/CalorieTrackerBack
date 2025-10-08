using CalorieTracker.Graphql.Types;
using CalorieTracker.Models;
using CalorieTracker.Repositories;
using CalorieTracker.Repositories.Nutrition;
using GraphQL;
using GraphQL.Builders;
using GraphQL.Resolvers;
using GraphQL.Types;
using System.Data;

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
                    var userContext = context.UserContext as GraphqlUserContext;
                    int userId = userContext?.UserId
                        ?? throw new InvalidOperationException();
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
                    var userContext = context.UserContext as GraphqlUserContext;
                    int userId = userContext?.UserId
                             ?? throw new InvalidOperationException();
                    return await foodItemRepository.DeleteAsync(id, userId);
                });
        }
    }
}
