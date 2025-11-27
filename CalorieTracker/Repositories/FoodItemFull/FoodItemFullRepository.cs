using CalorieTracker.Data;
using CalorieTracker.Models;
using CalorieTracker.Repositories.Nutrition;
using System;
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

                Calorie calorie;
                Nutrient nutrient;

                var nutrientRrepository = new NutrientRepository(_db, _dbFactory);
                var calorieRepository = new CalorieRepository(_db, _dbFactory);
                if (param.Fat != null)
                {
                    nutrient = await nutrientRrepository.CreateAsync(new Nutrient()
                    {
                        Fat = Convert.ToDecimal(param.Fat),
                        Protein = Convert.ToDecimal(param.Protein),
                        Carbohydrates = Convert.ToDecimal(param.Carbohydrates),
                        FoodItemId = foodItem.Id
                    });

                    calorie = await calorieRepository.CreateAsync(new Calorie()
                    {
                        CalorieAmount = Utility.NutritionParser
                                    .GetCalorieAmount(nutrient.Fat, nutrient.Protein, nutrient.Carbohydrates),
                        FoodItemId = foodItem.Id
                    });
                }
                else
                {
                    calorie = await calorieRepository.CreateAsync(new Calorie()
                    {
                        CalorieAmount = Convert.ToDecimal(param.CalorieAmount),
                        FoodItemId = foodItem.Id
                    });

                    var nutrientParser = Utility.NutritionParser
                                     .GetNutrientAmount(calorie.CalorieAmount);

                    nutrient = await nutrientRrepository.CreateAsync(new Nutrient()
                    {
                        Fat = nutrientParser.Fat,
                        Protein = nutrientParser.Protein,
                        Carbohydrates = nutrientParser.Carbohydrates,
                        FoodItemId = foodItem.Id
                    });

                }
                return new FoodItemFullResult() { FoodItem = foodItem, Nutrient = nutrient, Calorie = calorie };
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

        public async Task<FoodItemFullResult> DeleteAsync(int userId, int foodItemId)
        {
            var foodItemRepository = new FoodItemRepository(_db, _dbFactory);
            var foodItem = await foodItemRepository.GetByIdAsync(foodItemId);
            if (foodItem != null && foodItem.UserId != userId)
            {
                throw new Exception("Invalid food item to delete");
            }

            CalorieRepository calorieRepository = new(_db, _dbFactory);
            NutrientRepository nutrientRepository = new(_db, _dbFactory);

            Calorie? calorie = await calorieRepository.GetByFoodItemIdAsync(foodItemId);
            if (calorie != null)
            {
                calorie = await calorieRepository.DeleteAsync(calorie.Id);
            }
            Nutrient? nutrient = await nutrientRepository.GetByFoodItemIdAsync(foodItemId);
            if (nutrient != null)
            {
                nutrient = await nutrientRepository.DeleteAsync(nutrient.Id);
            }


            FoodEntryRepository foodEntryRepository = new(_db);
            var foodEntries = await foodEntryRepository.GetByFoodItemIdAsync(foodItemId, userId);
            if (foodEntries != null)
            {
                foreach (var foodEntry in foodEntries)
                {
                    await foodEntryRepository.DeleteAsync(foodEntry.Id, userId);
                }
            }
            foodItem = await foodItemRepository.DeleteAsync(foodItemId, userId);

            return new FoodItemFullResult() {Calorie = calorie, Nutrient = nutrient, FoodItem = foodItem };
        }
    }
}
