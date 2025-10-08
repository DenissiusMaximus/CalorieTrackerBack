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
                    var userContext = context.UserContext as GraphqlUserContext;
                    int userId = userContext?.UserId
                             ?? throw new InvalidOperationException();
                    return await foodItemRepository.GetAllAsync(userId);
                });
        }
    }
}
