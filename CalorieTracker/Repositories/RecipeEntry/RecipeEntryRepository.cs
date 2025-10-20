using System.Data;
using CalorieTracker.Models;
using Dapper;

namespace CalorieTracker.Repositories;

public class RecipeEntryRepository : IRecipeEntryRepository
{
    private readonly IDbConnection _db;
    
    public RecipeEntryRepository(IDbConnection db)
    {
        _db = db;
    }

    public async Task<RecipeEntry?> CreateMealEntry(RecipeEntry recipeEntry)
    {
        var sql = @"INSERT INTO Recipe_Entry
            (recipe_id, meal_entry_id)
            VALUES (@RecipeId, @MealEntryId);
            SELECT CAST(SCOPE_IDENTITY() as int);";
        
        var id = await _db.QuerySingleAsync<int?>(sql, new
        {
            RecipeId = recipeEntry.RecipeId,
            MealEntryId = recipeEntry.MealEntryId
        });
        
        if(id is null)
            return null;
        
        recipeEntry.Id = id.Value;
        return recipeEntry;
    }

    public async Task<IEnumerable<RecipeEntry>?> GetByMealEntryIdAsync(int mealEntryId)
    {
        var sql = @"SELECT id, recipe_id AS RecipeId, meal_entry_id AS MealEntryId 
            FROM Recipe_Entry WHERE meal_entry_id = @mealEntryId";

        var res = await _db.QueryAsync<RecipeEntry>(sql, new { mealEntryId });
        
        return res;
    }
    
    public async Task<IEnumerable<RecipeEntry>> GetByRecipeIdAsync(int recipeId)
    {
        var sql = @"SELECT id, recipe_id AS RecipeId, meal_entry_id AS MealEntryId 
            FROM Recipe_Entry WHERE recipe_id = @recipeId";

        if (_db.State != ConnectionState.Open)
        {
            _db.Open();
        }

        return await _db.QueryAsync<RecipeEntry>(sql, new { recipeId });
    }
    
}