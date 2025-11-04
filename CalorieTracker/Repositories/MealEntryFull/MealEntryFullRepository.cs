using System.Data;
using CalorieTracker.Models;

namespace CalorieTracker.Repositories;

public class MealEntryFullRepository(IDbConnection db) : IMealEntryFullRepository
{
    public async Task<List<MealEntryFull>?> CreateAsync<T>(DateTime? consumedAt, int userId, T mealEntryItem, int mealTypeId, decimal weightGrams) where T : IMealEntryItem
    {
        consumedAt ??= DateTime.Now;
    
        var mealEntryRepo = new MealEntryRepository(db);

        MealEntry? mealEntry = await mealEntryRepo.GetByConsumedAtAsync(userId, consumedAt.Value,  mealTypeId)
            .ContinueWith(t => t.Result.FirstOrDefault());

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

        if (typeof(T) == typeof(FoodItem))
        {
            var foodEntryRepo = new FoodEntryRepository(db);
            
            var newFoodEntry = new FoodEntry {
                FoodItemId = mealEntryItem.Id, 
                MealEntryId = mealEntry.Id, 
                WeightGrams = weightGrams };   
            
            var res = await foodEntryRepo.CreateAsync(newFoodEntry);
        }
        else if (typeof(T) == typeof(Recipe))
        {
            var recipeEntryRepo = new RecipeEntryRepository(db);
            
            var newRecipe = new RecipeEntry
            {
                RecipeId = mealEntryItem.Id,
                MealEntryId = mealEntry.Id,
                WeightGrams = weightGrams
            };
            
            await recipeEntryRepo.CreateAsync(newRecipe);
        }
        
    
        return null;
    }

    public async Task<List<MealEntryFull>?> GetFullMealEntriesByDateAsync(int userId, DateTime date)
    {
        date = date.Date;

        var mealEntryRepo = new MealEntryRepository(db);
        var mealEntries = await mealEntryRepo.GetByConsumedAtAsync(userId, date);

        var mealEntryFullList = new List<MealEntryFull>();

        foreach (var mealEntry in mealEntries)
        {
            var mealEntryFull = await GetFullMealEntryAsync(mealEntry.Id);

            if (mealEntryFull is not null)
                mealEntryFullList.Add(mealEntryFull);
        }

        return mealEntryFullList;
    }

    public async Task<List<MealEntryFull>?> GetFullMealEntriesByUserIdAsync(int userId)
    {
        var mealEntryRepo = new MealEntryRepository(db);
        var mealEntries = await mealEntryRepo.GetByUserIdAsync(userId);

        if (mealEntries is null)
            return null;

        var mealEntryFullList = new List<MealEntryFull>();

        foreach (var mealEntry in mealEntries)
        {
            var mealEntryFull = await GetFullMealEntryAsync(mealEntry.Id);

            if (mealEntryFull is not null)
                mealEntryFullList.Add(mealEntryFull);
        }

        return mealEntryFullList;
    }

    public async Task<MealEntryFull?> GetFullMealEntryAsync(int id)
    {
        var mealEntryRepo = new MealEntryRepository(db);
        var mealEntry = await mealEntryRepo.GetByIdAsync(id);


        var recipeEntryRepo = new RecipeEntryRepository(db);
        var recipeEntries = await recipeEntryRepo.GetByMealEntryIdAsync(id);
        var recipes = new List<Recipe>();


        if (recipeEntries is not null)
        {
            var recipeRepo = new RecipeRepository(db);

            foreach (var recipeEntry in recipeEntries)
            {
                var res = await recipeRepo.GetByIdAsync(recipeEntry.RecipeId);

                if (res is not null)
                    recipes.Add(res);
            }
        }

        var foodEntryRepo = new FoodEntryRepository(db);
        var foodEntries = await foodEntryRepo.GetByMealEntryIdAsync(id);

        var foodItemRepo = new FoodItemRepository(db);

        var foodItems = new List<FoodItem>();

        if (foodEntries is not null)
        {
            foreach (var foodEntry in foodEntries)
            {
                var res = await foodItemRepo.GetByIdAsync(foodEntry.FoodItemId);

                if (res is not null)
                    foodItems.Add(res);
            }
        }

        return new MealEntryFull
        {
            MealEntry = mealEntry,
            Recipes = recipes,
            FoodItems = foodItems
        };
    }
}