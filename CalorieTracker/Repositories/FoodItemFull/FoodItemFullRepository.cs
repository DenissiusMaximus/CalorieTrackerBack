using CalorieTracker.Data;
using CalorieTracker.Models;
using CalorieTracker.Repositories.Nutrition;
using System.Data;
namespace CalorieTracker.Repositories
{
    public class FoodItemFullRepository : IFoodItemFullRepository
    {
        private readonly IDbConnection _db;
        private readonly IDbConnectionFactory _dbFactory;

        public FoodItemFullRepository(IDbConnection db, IDbConnectionFactory dbFactory)
        {
            _db = db;
            _dbFactory = dbFactory;
        }


        public async Task<FoodItemFullResult> CreateAsync(FoodItemFull param)
        {
            if (param.ExternalId == null)
            {
                var foodItemRepository = new FoodItemRepository(_db, _dbFactory);
                var foodItem = await foodItemRepository.CreateAsync(
                    param.Name,
                    param.UserId,
                    param.ExternalId
                 );

                if (param.CalorieAmount != null)
                {
                    var calorieRepository = new CalorieRepository(_db, _dbFactory);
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
                    var nutrientRrepository = new NutrientRepository(_db, _dbFactory);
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

        public async Task<IEnumerable<FoodItemFullResult?>?> GetFoodByNameAsync(string name, int userId)
        {
            var foodItemRepo = new FoodItemRepository(_db, _dbFactory);
            IEnumerable<FoodItem?> foodItems = await foodItemRepo.GetByNameAsync(name, userId);
            return await GetFoodAsync(foodItems);
        }

        public async Task<IEnumerable<FoodItemFullResult?>?> GetAllAsync(int userId)
        {
            var foodItemRepo = new FoodItemRepository(_db, _dbFactory);
            IEnumerable<FoodItem?> foodItems = await foodItemRepo.GetAllAsync(userId);
            return await GetFoodAsync(foodItems);
        }

        public async Task<IEnumerable<FoodItemFullResult?>?> GetFoodAsync(IEnumerable<FoodItem?> foodItems)
        {
            if (foodItems == null || !foodItems.Any())
            {
                return null;
            }
            else
            {
                var foodItemList = new List<FoodItemFullResult>();
                var calorieRepo = new CalorieRepository(_db, _dbFactory);
                var nutrientRepo = new NutrientRepository(_db, _dbFactory);

                foreach (var foodItem in foodItems)
                {
                    if (foodItem == null)
                    {
                        continue;
                    }

                    if (foodItem.ExternalId == null)
                    {
                        var calorie = await calorieRepo.GetByFoodItemIdAsync(foodItem.Id);
                        var nutrient = await nutrientRepo.GetByFoodItemIdAsync(foodItem.Id);

                        var random = new Random();

                        if (calorie == null && nutrient != null)
                        {
                            calorie = new Calorie()
                            {
                                Id = random.Next(),
                                CalorieAmount = Utility.NutritionParser
                                    .GetCalorieAmount(nutrient.Fat, nutrient.Protein, nutrient.Carbohydrates),
                                FoodItemId = foodItem.Id,
                            };
                        }
                        else if (nutrient == null && calorie != null)
                        {
                            nutrient = Utility.NutritionParser
                                    .GetNutrientAmount(calorie.CalorieAmount);
                            nutrient.FoodItemId = foodItem.Id;
                            nutrient.Id = random.Next();

                        }
                        foodItemList.Add(new FoodItemFullResult()
                        {
                            Calorie = calorie,
                            Nutrient = nutrient,
                            FoodItem = foodItem
                        });
                    }
                    else
                    {
                        // fatsecret api
                    }
                }

                return foodItemList;
            }
        }
    }
}
