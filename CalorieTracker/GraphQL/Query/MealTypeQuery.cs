using System.Data;
using CalorieTracker.GraphQL.Types;
using CalorieTracker.Repositories;
using GraphQL;
using GraphQL.Types;

namespace CalorieTracker.GraphQL
{
    public class MealTypeQuery: ObjectGraphType
    {
        public MealTypeQuery(IServiceProvider sp) 
        {
            var mealTypeRepository = sp.GetRequiredService<IMealTypeRepository>();
            
            Field<ListGraphType<MealTypeType>>("mealTypes").Argument<NonNullGraphType<IntGraphType>>("userId").ResolveAsync(async context => 
            {
                var userId = context.GetArgument<int>("userId");
                return await mealTypeRepository.GetAllAsync(userId);
            });

            Field<MealTypeType>("mealType").Argument<NonNullGraphType<IntGraphType>>("mealTypeId").ResolveAsync(async context =>
            {
                var recipeId = context.GetArgument<int>("mealTypeId");
                return await mealTypeRepository.GetByIdAsync(recipeId);
            });
        }
    }
}
