using CalorieTracker.Models;
using CalorieTracker.Repositories.Nutrition;
using System;
using System.Data;
using System.Linq;

namespace CalorieTracker.Repositories;

public class MealEntryFullRepository(
    IMealEntryRepository mealEntryRepo,
    IFoodEntryRepository foodEntryRepo,
    IRecipeEntryRepository recipeEntryRepo,
    IMealTypeRepository mealTypeRepo,
    IRecipeRepository recipeRepo,
    IFoodItemRepository foodItemRepo,
    INutritionRepository<Calorie> calorieRepo,
    INutritionRepository<Nutrient> nutrientRepo)
    : IMealEntryFullRepository
{
    public async Task<bool> DeleteAsync(int mealEntryId, int userId)
    {
        var mealEntry = await mealEntryRepo.GetByIdAsync(mealEntryId);
        var id = mealEntry?.Id ?? 0;

        if (mealEntry is null || mealEntry.UserId != userId)
            return false;

        return await mealEntryRepo.DeleteAsync(id);
    }


    private async Task<MealEntry> GetMealEntry(DateTime? consumedAt, int userId, int? mealTypeId)
    {
        consumedAt ??= DateTime.Now;
        
        var mealEntries = await mealEntryRepo.GetByConsumedAtAsync(userId, consumedAt.Value, mealTypeId);
        var mealEntry = mealEntries.FirstOrDefault();

        if (mealEntry is null)
        {
            var newMealEntry = new MealEntry
            {
                UserId = userId,
                MealTypeId = mealTypeId,
                ConsumedAt = consumedAt.Value
            };
            mealEntry = await mealEntryRepo.CreateAsync(newMealEntry)
                        ?? throw new Exception("Failed to create MealEntry");
        }
        
        return mealEntry;
    }
    
    public async Task<bool> CreateAsync(DateTime? consumedAt, int userId, FoodItem mealEntryItem, int? mealTypeId, decimal weightGrams)
    {
        var mealEntry = await GetMealEntry(consumedAt, userId, mealTypeId);
        
        var newFoodEntry = new FoodEntry {
            UserId = userId,
            FoodItemId = mealEntryItem.Id, 
            MealEntryId = mealEntry.Id, 
            WeightGrams = weightGrams };   
        
        var res = await foodEntryRepo.CreateAsync(newFoodEntry);
    
        return res is not null;
    }
    
    public async Task<bool> CreateAsync(DateTime? consumedAt, int userId, Recipe mealEntryItem, int? mealTypeId, decimal weightGrams)
    {
        var mealEntry = await GetMealEntry(consumedAt, userId, mealTypeId);
        
       
        var newRecipe = new RecipeEntry
        {
            UserId = userId,
            RecipeId = mealEntryItem.Id,
            MealEntryId = mealEntry.Id,
            WeightGrams = weightGrams
        };
        
        var res = await recipeEntryRepo.CreateAsync(newRecipe);
        
        return res is not null;
    }

    public async Task<List<MealEntryFull>?> GetByDateAsync(int userId, DateTime date)
    {
        date = date.Date;

        var mealEntries = await mealEntryRepo.GetByConsumedAtAsync(userId, date);

        var mealEntryFullList = new List<MealEntryFull>();

        foreach (var mealEntry in mealEntries)
        {
            var mealEntryFull = await GetByIdAsync(mealEntry.Id, userId);

            if (mealEntryFull is not null)
                mealEntryFullList.Add(mealEntryFull);
        }

        return mealEntryFullList;
    }

    public async Task<List<MealEntryFull>?> GetByUserIdAsync(int userId)
    {
        var mealEntries = await mealEntryRepo.GetByUserIdAsync(userId);

        if (mealEntries is null)
            return null;

        var mealEntryFullList = new List<MealEntryFull>();

        foreach (var mealEntry in mealEntries)
        {
            var mealEntryFull = await GetByIdAsync(mealEntry.Id, userId);

            if (mealEntryFull is not null)
                mealEntryFullList.Add(mealEntryFull);
        }

        return mealEntryFullList;
    }
    
    public async Task<MealEntryFoodItem> CreateModel(FoodItem foodItem, FoodEntry foodEntry)
    {
        Nutritions calculatedNutritions = new();

        var calorie = await calorieRepo.GetByFoodItemIdAsync(foodItem.Id);
        calculatedNutritions.CalorieAmount = calorie?.CalorieAmount ?? 0;
        
        var nutrient = await nutrientRepo.GetByFoodItemIdAsync(foodItem.Id);
        calculatedNutritions.Carbohydrates = nutrient?.Carbohydrates ?? 0;
        calculatedNutritions.Fat = nutrient?.Fat ?? 0;
        calculatedNutritions.Protein = nutrient?.Protein ?? 0;

        MealEntryFoodItem newMealEntryFoodItem = new MealEntryFoodItem
        {
            FoodItem = foodItem,
            Nutritions = calculatedNutritions,
            FoodEntryId = foodEntry.Id,
            WeightGrams = foodEntry.WeightGrams
        };
            
        return newMealEntryFoodItem;
    }

    public async Task<MealEntryRecipe> CreateModel(Recipe recipe, RecipeEntry recipeEntry)
    {
        List<FoodItem> allFoodItems = new(5);

        var ingridients = await recipeRepo.GetIngridientsAsync(recipe.Id);
        if (ingridients.Any())
        {
            foreach (var ingridient in ingridients)
            {
                var foodItem = await foodItemRepo.GetByIdAsync(ingridient.FoodItemId);
                if (foodItem is not null)
                {
                    allFoodItems.Add(foodItem);
                }
            }
        }

        Nutritions calculatedNutritions = new();

        foreach (var item in allFoodItems)
        {
            var calorie = await calorieRepo.GetByFoodItemIdAsync(item.Id);
            var nutrient = await nutrientRepo.GetByFoodItemIdAsync(item.Id);
            calculatedNutritions.CalorieAmount += calorie?.CalorieAmount ?? 0;
            calculatedNutritions.Carbohydrates += nutrient?.Carbohydrates ?? 0;
            calculatedNutritions.Fat += nutrient?.Fat ?? 0;
            calculatedNutritions.Protein += nutrient?.Protein ?? 0;
        }

        MealEntryRecipe newMealEntryRecipe = new MealEntryRecipe
        {
            Recipe = recipe,
            Nutritions = calculatedNutritions,
            RecipeEntryId = recipeEntry.Id,
            WeightGrams = recipeEntry.WeightGrams
        };

        return newMealEntryRecipe;
    }

    public async Task<List<MealEntryFull>?> GetLastMealEntries(int userId, int limit = 5)
    {
        var list = await GetByUserIdAsync(userId);
        if (list == null)
        {
            return null;
        }
        list = list.OrderByDescending(m => m.ConsumedAt).ToList();

        var limitItems = new List<MealEntryFull>();
        var allFoodItems = new HashSet<int>();

        foreach (var mealEntry in list)
        {
            if (limit == 0)
            {
                break;
            }

            if (mealEntry == null || mealEntry?.FoodItems == null)
            {
                continue;
            }
            int mealEntryCount = mealEntry.FoodItems.Count();

            var index = limitItems.Count();
            limitItems.Add(mealEntry);
            var filteredFoodItems = new List<MealEntryFoodItem>(); 
            getFilteredItems(mealEntry.FoodItems, filteredFoodItems);
            limitItems[index].FoodItems = filteredFoodItems;
            limit -= filteredFoodItems.Count();
        }

        void getFilteredItems(List<MealEntryFoodItem> foodItems, List<MealEntryFoodItem> filteredFoodItems){
            int length = 0;
            foreach (var foodItem in foodItems)
            {
                if(length >= limit)
                {
                    break;
                }
                if (foodItem == null || allFoodItems.Contains(foodItem.FoodItem.Id))
                {
                    continue;
                }

                filteredFoodItems.Add(foodItem);
                allFoodItems.Add(foodItem.FoodItem.Id);
                length++;
            }
        }

        return limitItems;
    }

    public async Task<MealEntryFull?> GetByIdAsync(int id, int userId)
    {
        var mealEntry = await mealEntryRepo.GetByIdAsync(id);

        var consumedAt = mealEntry?.ConsumedAt;

        MealType? mealType = null;

        if (mealEntry is not null)
            if (mealEntry.MealTypeId is not null)
                mealType = await mealTypeRepo.GetByIdAsync(mealEntry.MealTypeId.Value);

        var recipeEntries = await recipeEntryRepo.GetByMealEntryIdAsync(id, userId);
        var recipes = new List<MealEntryRecipe>();

        if (recipeEntries is not null)
        {
            foreach (var recipeEntry in recipeEntries)
            {
                var res = await recipeRepo.GetByIdAsync(recipeEntry.RecipeId);

                if (res is not null)
                    recipes.Add(await CreateModel(res, recipeEntry));
            }
        }

        var foodEntries = await foodEntryRepo.GetByMealEntryIdAsync(id, userId);

        var foodItems = new List<MealEntryFoodItem>();

        List<FoodItem> allFoodItems = new();

        if (foodEntries is not null)
        {
            foreach (var foodEntry in foodEntries)
            {
                var res = await foodItemRepo.GetByIdAsync(foodEntry.FoodItemId);

                if (res is not null)
                {
                    foodItems.Add(await CreateModel(res, foodEntry));
                    allFoodItems.Add(res);
                }
            }
        }

        var nutritions = new Nutritions();

        foreach (var item in recipes)
        {
            var ingridients = await recipeRepo.GetIngridientsAsync(item.Recipe.Id);

            if (ingridients.Any())
            {
                foreach (var ingridient in ingridients)
                {
                    var foodItem = await foodItemRepo.GetByIdAsync(ingridient.FoodItemId);
                    if (foodItem is not null)
                    {
                        allFoodItems.Add(foodItem);
                    }
                }
            }
        }

        foreach (var item in allFoodItems)
        {

            var calorie = await calorieRepo.GetByFoodItemIdAsync(item.Id);
            var nutrient = await nutrientRepo.GetByFoodItemIdAsync(item.Id);
            var random = new Random();

            if (calorie == null && nutrient == null)
            {
                return null;
            }

            if (calorie == null && nutrient != null)
            {
                calorie = new Calorie()
                {
                    Id = random.Next(),
                    CalorieAmount = Utility.NutritionParser
                        .GetCalorieAmount(nutrient.Fat, nutrient.Protein, nutrient.Carbohydrates),
                    FoodItemId = item.Id,
                };
            }
            else if (nutrient == null && calorie != null)
            {
                nutrient = Utility.NutritionParser
                        .GetNutrientAmount(calorie.CalorieAmount);
                nutrient.FoodItemId = item.Id;
                nutrient.Id = random.Next();
            }
            if(calorie==null || nutrient == null)
            {
                break;
            }
            nutritions.CalorieAmount = calorie.CalorieAmount;
            nutritions.Carbohydrates = nutrient.Carbohydrates;
            nutritions.Fat = nutrient.Fat;
            nutritions.Protein = nutrient.Protein;
        }

        return new MealEntryFull
        {
            MealType = mealType,
            Recipes = recipes,
            FoodItems = foodItems,
            ConsumedAt = consumedAt,
            Nutritions = nutritions
        };
    }
}