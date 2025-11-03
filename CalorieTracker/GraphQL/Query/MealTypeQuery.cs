using System.Data;
using CalorieTracker.Graphql;
using CalorieTracker.GraphQL.Types;
using CalorieTracker.Repositories;
using GraphQL;
using GraphQL.Types;

namespace CalorieTracker.GraphQL
{
    public class MealTypeQuery : ObjectGraphType
    {
        public MealTypeQuery(IMealTypeRepository mealTypeRepository)
        {
            Field<ListGraphType<MealTypeType>>("mealTypes")
                .ResolveAsync(async context => { return await mealTypeRepository.GetAllAsync(context.GetUserId()); });

            Field<MealTypeType>("mealType")
                .Argument<NonNullGraphType<IntGraphType>>("mealTypeId").ResolveAsync(async context =>
                {
                    var recipeId = context.GetArgument<int>("mealTypeId");
                    return await mealTypeRepository.GetByIdAsync(recipeId);
                });
        }
    }
}