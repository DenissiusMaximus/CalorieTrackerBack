using CalorieTracker.Models;
using CalorieTracker.Repositories.Nutrition;
using System.Data;
namespace CalorieTracker.Repositories
{
    public class FoodItemFullRepository : IFoodItemFullRepository
    {
        private readonly IDbConnection _db;

        public FoodItemFullRepository(IDbConnection db)
        {
            _db = db;
        }


        public async Task<FoodItemFullResult> CreateAsync(FoodItemFull param)
        {
            if (param.ExternalId == null)
            {
                var foodItemRepository = new FoodItemRepository(_db);
                var foodItem = await foodItemRepository.CreateAsync(
                    param.Name,
                    param.UserId,
                    param.ExternalId
                 );

                if (param.CalorieAmount != null)
                {
                    var calorieRepository = new CalorieRepository(_db);
                    var calorie = await calorieRepository.CreateAsync(new Calorie()
                    {
                        CalorieAmount = Convert.ToDecimal(param.CalorieAmount),
                        FoodItemId = foodItem.Id
                    });

                    return new FoodItemFullResult() { FoodItem = foodItem, Calorie = calorie };
                }
                else if (param.Fat != null && param.Protein != null
                    && param.Carbohydrates != null)
                {
                    var nutrientRrepository = new NutrientRepository(_db);
                    var nutrient = await nutrientRrepository.CreateAsync(new Nutrient()
                    {
                        Fat = Convert.ToDecimal(param.Fat),
                        Protein = Convert.ToDecimal(param.Protein),
                        Carbohydrates = Convert.ToDecimal(param.Carbohydrates),
                        FoodItemId = foodItem.Id
                    });

                    return new FoodItemFullResult() { FoodItem = foodItem, Nutrient = nutrient };
                }
                else
                {
                    throw new Exception(@"Incorrect data! Calories and macronutrients fields 
                        cannot all be empty at the same time");
                }
            }
            else
            {
                // fatsecret api
                return new FoodItemFullResult()
                {
                    FoodItem = new FoodItem(),
                    Calorie = new Calorie()
                };
            }

        }
    }
}
