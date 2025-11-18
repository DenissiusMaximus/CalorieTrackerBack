using CalorieTracker.Graphql.Types;
using CalorieTracker.Models;
using GraphQL.Types;

namespace CalorieTracker.GraphQL.Types;

public class MealEntryRecipeType : ObjectGraphType<MealEntryRecipe>
{
    public MealEntryRecipeType()
    {
        Field<RecipeType>("recipe", resolve: ctx => ctx.Source.Recipe);
        Field<NutritionsType>("nutritions", resolve: ctx => ctx.Source.Nutritions);
        Field(x => x.RecipeEntryId);
        Field(x => x.WeightGrams);
    }
}