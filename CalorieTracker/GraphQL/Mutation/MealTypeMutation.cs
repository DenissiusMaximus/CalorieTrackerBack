using System.Data;
using CalorieTracker.Graphql;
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
        public MealTypeMutation(IMealTypeRepository mealTypeRepository) 
        {
            Field<MealTypeType>("addMealType").Argument<NonNullGraphType<StringGraphType>>("name").ResolveAsync(async context =>
            {
                var name = context.GetArgument<string>("name");
                return await mealTypeRepository.CreateAsync(new MealType { Name = name, UserId = context.GetUserId()});
            });

            Field<MealTypeType>("updateMealType").Argument<NonNullGraphType<UpdateMealTypeInputType>>("mealType").ResolveAsync(async context =>
            {
                var mealType = context.GetArgument<MealType>("mealType");
                mealType.UserId = context.GetUserId();
                return await mealTypeRepository.UpdateAsync(mealType);
            });

            Field<MealTypeType>("deleteMealType").Argument<NonNullGraphType<IntGraphType>>("id").ResolveAsync(async context =>
            {
                var id = context.GetArgument<int>("id");
                return await mealTypeRepository.DeleteAsync(id, context.GetUserId()); 
            });
        }
    }
}
