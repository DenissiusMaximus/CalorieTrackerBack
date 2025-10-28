using System.Data;
using CalorieTracker.Models;

namespace CalorieTracker.Repositories;

public class MealEntryFullRepository(IDbConnection db) : IMealEntryFullRepository
{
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
        
        
        if(recipeEntries is not null)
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
        
        if(foodEntries is not null)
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