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
        public FoodItemMutation(IServiceProvider sp)
        {
            var foodItemRepository = sp.GetRequiredService<IFoodItemRepository>();
            
            Field<FoodItemType>("createFoodItem")
             .Argument<NonNullGraphType<StringGraphType>>("name")
             .Argument<NonNullGraphType<IntGraphType>>("userId")
             .Argument<IntGraphType>("externalId")
             .ResolveAsync(async context =>
             {
                 string name = context.GetArgument<string>("name");
                 int userId = context.GetArgument<int>("userId");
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
             .Argument<NonNullGraphType<IntGraphType>>("userId")
             .ResolveAsync(async context =>
             {
                 int id = context.GetArgument<int>("id");
                 int userId = context.GetArgument<int>("userId");
                 return await foodItemRepository.DeleteAsync(id, userId);
             });

            Field<FoodItemType>("getFoodItemById")
             .Argument<NonNullGraphType<IntGraphType>>("id")
             .ResolveAsync(async context =>
             {
                 int id = context.GetArgument<int>("id");
                 return await foodItemRepository.GetByIdAsync(id);
             });

            Field<ListGraphType<FoodItemType>>("getAllFoodItems")
            .Argument<NonNullGraphType<IntGraphType>>("userId")
            .ResolveAsync(async context =>
            {
                int userId = context.GetArgument<int>("userId");
                return await foodItemRepository.GetAllAsync(userId);
            });
        }
    }
}
