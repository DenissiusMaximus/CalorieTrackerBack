using CalorieTracker.Models;
using CalorieTracker.Repositories.Nutrition;
using System;
using System.Data;
using Microsoft.JSInterop.Infrastructure;

namespace CalorieTracker.Repositories;

public class MealEntryFullRepository(
    IMealEntryRepository mealEntryRepo,
    IFoodEntryRepository foodEntryRepo,
    IRecipeEntryRepository recipeEntryRepo,
    IMealTypeRepository mealTypeRepo)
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
        var mealEntries = await mealEntryRepo.GetByConsumedAtAsync(userId, date);
        
        var ids = mealEntries.Select(x => x.Id).ToList();
        
        return await GetByIdAsync(ids, userId);
    }

    public async Task<List<MealEntryFull>?> GetByUserIdAsync(int userId)
    {
        var mealEntries = await mealEntryRepo.GetByUserIdAsync(userId);

        var ids = mealEntries.Select(x => x.Id).ToList();

        return await GetByIdAsync(ids, userId);
    }
    
    public async Task<List<MealEntryFull>?> GetByIdAsync(IEnumerable<int> ids, int userId)
    {
        var idList = ids.ToList();

        var mealEntriesRaw = await mealEntryRepo.GetByIdAsync(idList);
        var mealEntries = mealEntriesRaw.ToList();
        
        var mealTypeIds = mealEntries.Select(x => x.MealTypeId)
            .Where(x => x.HasValue)
            .Select(x => x!.Value)
            .ToList();
        
        var mealTypes = await mealTypeRepo.GetByIdAsync(mealTypeIds);
        
        var foodEntries = await foodEntryRepo.GetByMealEntryIdAsync(idList, userId);
        var recipeEntries = await recipeEntryRepo.GetByMealEntryIdAsync(idList, userId);
        
        
        var foodByMealEntry = foodEntries
            .GroupBy(f => f.MealEntryId)
            .ToDictionary(g => g.Key, g => g.ToList());
        
        var recipeByMealEntry = recipeEntries
            .GroupBy(r => r.MealEntryId)
            .ToDictionary(g => g.Key, g => g.ToList());
        
        List<MealEntryFull> mealEntriesFull = new();

        if(mealEntries.Any())
            foreach (var mealEntry in mealEntries)
            {
                var newMealEntry = new MealEntryFull();
                newMealEntry.MealType = mealTypes?.FirstOrDefault(x => x.Id == mealEntry.MealTypeId);
                newMealEntry.ConsumedAt = mealEntry?.ConsumedAt;
                
                var foodEntryList = foodByMealEntry.GetValueOrDefault(mealEntry.Id);
                List<MealEntryFoodItem> mealEntryFoodItems = new();

                if(foodEntryList is not null && foodEntryList.Any())
                    foreach (var dto in foodEntryList)
                    {
                        mealEntryFoodItems.Add(await CreateModel(dto));
                    }

                newMealEntry.FoodItems = mealEntryFoodItems;
                
                var recipeEntryList = recipeByMealEntry.GetValueOrDefault(mealEntry.Id);
                
                var recipeEntryById = recipeEntryList?
                    .GroupBy(r => r.RecipeEntryId)
                    .ToDictionary(g => g.Key, g => g.ToList());
                
                List<MealEntryRecipe> mealEntryRecipes = new();
                
                if(recipeEntryList is not null && recipeEntryList.Any())
                    foreach (var dto in recipeEntryList)
                    {
                        if (recipeEntryById is not null && recipeEntryById.Any())
                        {
                            var flat = recipeEntryById.GetValueOrDefault(dto.RecipeEntryId);
                            if (flat is null)
                                continue;
                        
                            mealEntryRecipes.Add(await CreateModel(flat));
                        }
                    }
                
                newMealEntry.Recipes = mealEntryRecipes;
                newMealEntry.FoodItems = mealEntryFoodItems;
                newMealEntry.Nutritions = await NutritionsFromMealEntryItems(mealEntryFoodItems, mealEntryRecipes);
                
                
                mealEntriesFull.Add(newMealEntry);
            }
        
        return mealEntriesFull;
    }

    private async Task<Nutritions> NutritionsFromMealEntryItems(List<MealEntryFoodItem> mealEntryFoodItems, List<MealEntryRecipe> mealEntryRecipes)
    {
        
        var nutritions = new Nutritions
        {   
            CalorieAmount = mealEntryFoodItems.Sum(x => x.Nutritions.CalorieAmount *  x.WeightGrams / 100)
                            + mealEntryRecipes.Sum(x => x.Nutritions.CalorieAmount * x.WeightGrams / 100),
            
            Carbohydrates = mealEntryFoodItems.Sum(x => x.Nutritions.Carbohydrates *  x.WeightGrams / 100)
                            + mealEntryRecipes.Sum(x => x.Nutritions.Carbohydrates * x.WeightGrams / 100),
            
            Fat = mealEntryFoodItems.Sum(x => x.Nutritions.Fat *  x.WeightGrams / 100)
                            + mealEntryRecipes.Sum(x => x.Nutritions.Fat * x.WeightGrams / 100),
            
            Protein = mealEntryFoodItems.Sum(x => x.Nutritions.Protein *  x.WeightGrams / 100)
                            + mealEntryRecipes.Sum(x => x.Nutritions.Protein * x.WeightGrams / 100),
                    
        };
        
        return nutritions;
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
    
    private async Task<MealEntryFoodItem> CreateModel(FoodEntryDto foodEntryDto)
    {
        Nutritions calculatedNutritions = new();

        calculatedNutritions.CalorieAmount = foodEntryDto.NutritionCalorieAmount ?? 0;
        
        calculatedNutritions.Carbohydrates = foodEntryDto.NutritionCarbohydrates ?? 0;
        calculatedNutritions.Fat = foodEntryDto.NutritionFat ?? 0;
        calculatedNutritions.Protein = foodEntryDto.NutritionProtein ?? 0;

        MealEntryFoodItem newMealEntryFoodItem = new MealEntryFoodItem
        {
            FoodItem = new FoodItem
            {
                CreatedAt = foodEntryDto.FoodItemCreatedAt,
                ExternalId = foodEntryDto.FoodItemExternalId,
                Id = foodEntryDto.FoodItemId,
                Name = foodEntryDto.FoodItemName,
                UserId = foodEntryDto.FoodItemUserId,
            },
            Nutritions = calculatedNutritions,
            FoodEntryId = foodEntryDto.FoodEntryId,
            WeightGrams = foodEntryDto.FoodEntryWeightGrams
        };
            
        return newMealEntryFoodItem;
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
    
    private async Task<MealEntryRecipe> CreateModel(List<RecipeEntryDto> flat)
    {
        List<Ingredient> ingredients = new();

        foreach (var dto in flat)
        {
            var newFoodItem = new FoodItem
            {
                CreatedAt = dto.FoodItemCreatedAt ?? DateTime.Now,
                Name = dto.FoodItemName,
                UserId = dto.RecipeUserId,
                ExternalId = dto.FoodItemExternalId,
                Id = dto.FoodItemId
            };
            
            if(ingredients.Any(x => x.Id == dto.IngredientId))
                continue;

            var newIngredient = new Ingredient
            {
                FoodItemId = dto.FoodItemId,
                FoodItem = newFoodItem,
                Id = dto.IngredientId,
                RecipeId = dto.RecipeId,
                WeightGrams = dto.IngredientWeightGrams
            };
            
            ingredients.Add(newIngredient);
        }
        
        MealEntryRecipe newMealEntryRecipe = new MealEntryRecipe
        {
            Recipe = new Recipe
            {
                CreatedAt = flat[0].RecipeCreatedAt,
                Id = flat[0].RecipeId,
                Name = flat[0].RecipeName,
                Description = flat[0].RecipeDescription,
                Ingredients = ingredients,
                UserId = flat[0].RecipeUserId
            },
            RecipeEntryId = flat[0].RecipeEntryId,
            WeightGrams = flat[0].RecipeEntryWeightGrams,
            Nutritions = new Nutritions()
        };

        return newMealEntryRecipe;
    }
}