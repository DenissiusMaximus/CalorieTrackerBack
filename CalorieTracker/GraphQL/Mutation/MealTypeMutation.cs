using System.Data;
using CalorieTracker.GraphQL.Inputs;
using CalorieTracker.GraphQL.Types;
using CalorieTracker.Models;
using CalorieTracker.Repositories;
using GraphQL;
using GraphQL.Types;

namespace CalorieTracker.GraphQL
{
    public class MealTypeMutation: ObjectGraphType
    {
        public MealTypeMutation(IServiceProvider sp) 
        {
            var mealTypeRepository = sp.GetRequiredService<IMealTypeRepository>();
            
            Field<MealTypeType>("addMealType").Argument<NonNullGraphType<AddMealTypeInputType>>("mealType").ResolveAsync(async context => 
            {
                var mealType = context.GetArgument<MealType>("mealType");
                return await mealTypeRepository.CreateAsync(mealType);
            });

            Field<MealTypeType>("updateMealType").Argument<NonNullGraphType<UpdateMealTypeInputType>>("mealType").ResolveAsync(async context =>
            {
                var mealType = context.GetArgument<MealType>("mealType");
                return await mealTypeRepository.UpdateAsync(mealType);
            });

            Field<MealTypeType>("deleteMealType").Argument<NonNullGraphType<IntGraphType>>("id").Argument<NonNullGraphType<IntGraphType>>("userId").ResolveAsync(async context =>
            {
                var id = context.GetArgument<int>("id");
                var userId = context.GetArgument<int>("userId");
                return await mealTypeRepository.DeleteAsync(id, userId); 
            });
        }
    }
}
