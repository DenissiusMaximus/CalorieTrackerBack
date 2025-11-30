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

    public async Task<IEnumerable<RecipeEntryDto>> GetByMealEntryIdAsync(IEnumerable<int> mealEntryIds, int userId)
    {
        var sql = @"
            SELECT
                me.id            AS MealEntryId,
                me.consumed_at   AS MealEntryConsumedAt,
                
                re.id             AS RecipeEntryId,
                re.weight_grams   AS RecipeEntryWeightGrams,

                r.id              AS RecipeId,
                r.name            AS RecipeName,
                r.description     AS RecipeDescription,
                r.created_at      AS RecipeCreatedAt,
                r.user_id         AS RecipeUserId,

                ing.id            AS IngredientId,
                ing.weight_grams  AS IngredientWeightGrams,

                fi.id             AS FoodItemId,
                fi.name           AS FoodItemName,
                fi.external_id    AS FoodItemExternalId,
                fi.created_at     AS FoodItemCreatedAt,

                c.calorie_amount  AS NutritionCalorieAmount,
                n.fat             AS NutritionFat,
                n.protein         AS NutritionProtein,
                n.carbohydrates   AS NutritionCarbohydrates

            FROM Recipe_Entry re
                     JOIN Recipe r
                          ON r.id = re.recipe_id
                     LEFT JOIN Ingredient ing
                               ON ing.recipe_id = r.id
                     LEFT JOIN Food_Item fi
                               ON fi.id = ing.food_item_id
                     LEFT JOIN Calorie c
                               ON c.food_item_id = fi.id
                     LEFT JOIN Nutrient n
                               ON n.food_item_id = fi.id
                     LEFT JOIN Meal_Entry me 
                               ON me.id = re.meal_entry_id

            WHERE
                re.meal_entry_id IN @mealEntryIds
              AND re.user_id = @userId;
            ";

        return await _db.QueryAsync<RecipeEntryDto>(sql, new
        {
            mealEntryIds,
            userId
        });
    }

    public async Task<RecipeEntry?> CreateAsync(RecipeEntry recipeEntry)
    {
        var sql = @"INSERT INTO Recipe_Entry
            (recipe_id, meal_entry_id, user_id, weight_grams)
            VALUES (@RecipeId, @MealEntryId, @UserId, @WeightGrams);
            SELECT CAST(SCOPE_IDENTITY() as int);";

        var id = await _db.QuerySingleAsync<int?>(sql, new
        {
            UserId = recipeEntry.UserId,
            RecipeId = recipeEntry.RecipeId,
            MealEntryId = recipeEntry.MealEntryId,
            WeightGrams = recipeEntry.WeightGrams
        });

        if (id is null)
            return null;

        recipeEntry.Id = id.Value;
        return recipeEntry;
    }

    public async Task<IEnumerable<RecipeEntry>?> GetByMealEntryIdAsync(int mealEntryId, int userId)
    {
        var sql =
            @"SELECT id, recipe_id AS RecipeId, meal_entry_id AS MealEntryId, user_id AS UserId, weight_grams AS WeightGrams
            FROM Recipe_Entry WHERE meal_entry_id = @mealEntryId AND user_id = @userId";

        var res = await _db.QueryAsync<RecipeEntry>(sql, new { mealEntryId, userId });

        return res;
    }

    // public async Task<IEnumerable<RecipeEntry>> GetByRecipeIdAsync(int recipeId, int userId)
    // {
    //     var sql = @"SELECT id, recipe_id AS RecipeId, meal_entry_id AS MealEntryId, user_id AS UserId 
    //         FROM Recipe_Entry WHERE recipe_id = @recipeId";
    //
    //     if (_db.State != ConnectionState.Open)
    //     {
    //         _db.Open();
    //     }
    //     
    //     var res = await _db.QueryAsync<RecipeEntry>(sql, new { recipeId });
    //
    //     foreach (var entry in res)
    //     {
    //         
    //     }
    //
    //     return res;
    // }

    public async Task<RecipeEntry?> GetByIdAsync(int id)
    {
        var sql = @"SELECT id, recipe_id AS RecipeId, meal_entry_id AS MealEntryId, user_id AS UserId 
            FROM Recipe_Entry WHERE id = @id AND user_id = @userId";

        return await _db.QuerySingleOrDefaultAsync<RecipeEntry>(sql, new { id });
    }


    public async Task<bool> DeleteAsync(int recipeEntryId, int userId)
    {
        var sql = @"DELETE FROM Recipe_Entry WHERE id = @id AND user_id = @userId";

        if (_db.State != ConnectionState.Open)
        {
            _db.Open();
        }


        return await _db.ExecuteAsync(sql, new { id = recipeEntryId, userId = userId }) > 0;
    }
}