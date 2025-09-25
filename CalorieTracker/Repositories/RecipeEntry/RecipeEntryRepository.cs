using System.Data;
using CalorieTracker.Models;
using Dapper;

namespace CalorieTracker.Repositories;

public interface IRecipeEntryRepository
{
    Task<RecipeEntry> CreateMealEntry(RecipeEntry recipeEntry);
    Task<RecipeEntry?> GetByMealEntryIdAsync(int mealEntryId);
    Task<IEnumerable<RecipeEntry>> GetByRecipeIdAsync(int recipeId);
}

public class RecipeEntryRepository : IRecipeEntryRepository
{
    private readonly IDbConnection _db;
    
    public RecipeEntryRepository(IDbConnection db)
    {
        _db = db;
    }

    public async Task<RecipeEntry> CreateMealEntry(RecipeEntry recipeEntry)
    {
        try
        {
            var sql = @"INSERT INTO Recipe_Entry
                (recipe_id, meal_entry_id)
                VALUES (@RecipeId, @MealEntryId);
                SELECT CAST(SCOPE_IDENTITY() as int)";

            if (_db.State != ConnectionState.Open)
            {
                _db.Open();
            }
            
            var id = await _db.ExecuteAsync(sql, new
            {
                RecipeId = recipeEntry.RecipeId,
                MealEntryId = recipeEntry.MealEntryId
            });
            
            recipeEntry.Id = Convert.ToInt32(id);
            return recipeEntry;
        }
        catch (Exception ex)
        {
            throw new Exception("Error creating recipe entry", ex);
        }
    }

    public async Task<RecipeEntry?> GetByMealEntryIdAsync(int mealEntryId)
    {
        try
        {
            var sql = @"SELECT id, recipe_id AS RecipeId, meal_entry_id AS MealEntryId 
                FROM Recipe_Entry WHERE meal_entry_id = @mealEntryId";

            if (_db.State != ConnectionState.Open)
            {
                _db.Open();
            }

            return await _db.QuerySingleOrDefaultAsync<RecipeEntry>(sql, new { mealEntryId });
        }
        catch (Exception ex)
        {
            throw new Exception("Error getting recipe entry by meal entry id", ex);
        }
    }
    
    public async Task<IEnumerable<RecipeEntry>> GetByRecipeIdAsync(int recipeId)
    {
        try
        {
            var sql = @"SELECT id, recipe_id AS RecipeId, meal_entry_id AS MealEntryId 
                FROM Recipe_Entry WHERE recipe_id = @recipeId";

            if (_db.State != ConnectionState.Open)
            {
                _db.Open();
            }

            return await _db.QueryAsync<RecipeEntry>(sql, new { recipeId });
        }
        catch (Exception ex)
        {
            throw new Exception("Error getting recipe entries by recipe id", ex);
        }
    }
    
}