using System.Data;
using CalorieTracker.Graphql.Types;
using CalorieTracker.GraphQL.Types;
using CalorieTracker.Models;
using CalorieTracker.Repositories;
using GraphQL;
using GraphQL.Types;

namespace CalorieTracker.Graphql;

public class MealEntryQuery : ObjectGraphType<object>
{
    public MealEntryQuery(IMealEntryRepository mealEntryRepo, IMealEntryFullRepository mealEntryFullRepo)
    {
        Field<MealEntryFullType>("getByUserId")
            .ResolveAsync(async context =>
            {
                var id = context.GetUserId();

                var nutritions = new Nutritions();

                var mealEntries = await mealEntryFullRepo.GetByUserIdAsync(id);

                foreach (var item in mealEntries)
                {
                    Nutrient nutrient = new();
                    if (item?.Nutritions.Carbohydrates == null)
                    {
                        nutrient = Utility.NutritionParser
                                    .GetNutrientAmount(nutritions.CalorieAmount);
                    }
                    nutritions.CalorieAmount += item?.Nutritions.CalorieAmount ??
                        Utility.NutritionParser.GetCalorieAmount(nutritions.Fat, nutritions.Protein, nutritions.Carbohydrates);

                    nutritions.Carbohydrates += item?.Nutritions.Carbohydrates ?? nutrient.Carbohydrates;
                    nutritions.Fat += item?.Nutritions.Fat ?? nutrient.Fat;
                    nutritions.Protein += item?.Nutritions.Protein ?? nutrient.Protein;
                }

                return new
                {
                    nutritions,
                    mealEntries
                };
            });

        Field<MealEntryFullType>("getLastMealEntries")
           .ResolveAsync(async context =>
           {
               var id = context.GetUserId();

               var nutritions = new Nutritions();

               var mealEntries = await mealEntryFullRepo.GetLastMealEntries(id);

               foreach (var item in mealEntries)
               {
                   Nutrient nutrient = new();
                   if (item?.Nutritions.Carbohydrates == null)
                   {
                       nutrient = Utility.NutritionParser
                                   .GetNutrientAmount(nutritions.CalorieAmount);
                   }
                   nutritions.CalorieAmount += item?.Nutritions.CalorieAmount ??
                       Utility.NutritionParser.GetCalorieAmount(nutritions.Fat, nutritions.Protein, nutritions.Carbohydrates);

                   nutritions.Carbohydrates += item?.Nutritions.Carbohydrates ?? nutrient.Carbohydrates;
                   nutritions.Fat += item?.Nutritions.Fat ?? nutrient.Fat;
                   nutritions.Protein += item?.Nutritions.Protein ?? nutrient.Protein;
               }

               return new
               {
                   nutritions,
                   mealEntries
               };
           });

        Field<MealEntryFullType>("getByDate")
            .Argument<NonNullGraphType<DateGraphType>>("date")
            .ResolveAsync(async context =>
            {
                var id = context.GetUserId();
                var date = context.GetArgument<DateTime>("date");

                var nutritions = new Nutritions();

                var mealEntries = await mealEntryFullRepo.GetByDateAsync(id, date);
                
                if(mealEntries is not null)
                    foreach (var item in mealEntries)
                    {
                        Nutrient nutrient = new();
                        if (item?.Nutritions.Carbohydrates == null)
                        {
                            nutrient = Utility.NutritionParser
                                        .GetNutrientAmount(nutritions.CalorieAmount);
                        }
                        nutritions.CalorieAmount += item?.Nutritions.CalorieAmount ??
                            Utility.NutritionParser.GetCalorieAmount(nutritions.Fat, nutritions.Protein, nutritions.Carbohydrates);

                        nutritions.Carbohydrates += item?.Nutritions.Carbohydrates ?? nutrient.Carbohydrates;
                        nutritions.Fat += item?.Nutritions.Fat ?? nutrient.Fat;
                        nutritions.Protein += item?.Nutritions.Protein ?? nutrient.Protein;
                    }

                return new
                {
                    nutritions,
                    mealEntries
                };
            });

    }
}