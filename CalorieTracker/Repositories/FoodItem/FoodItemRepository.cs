using CalorieTracker.Data;
using CalorieTracker.Models;
using Dapper;
using Microsoft.AspNetCore.Http.HttpResults;
using System.Data;

namespace CalorieTracker.Repositories
{
    public class FoodItemRepository : IFoodItemRepository
    {
        private readonly IDbConnection _db;
        private readonly IDbConnectionFactory _dbFactory;

        public FoodItemRepository(IDbConnection db, IDbConnectionFactory dbFactory)
        {
            _db = db;
            _dbFactory = dbFactory;
        }


        public async Task<FoodItem> CreateAsync(string name, int userId, int? externalId)
        {
            if (_db.State != ConnectionState.Open)
                _db.Open();

            string sql = @"INSERT INTO Food_Item
                VALUES (@name, @userId, @createdAt, @externalId) SELECT SCOPE_IDENTITY()";

            DateTime dateNow = DateTime.Now;

            int id = await _db.QuerySingleAsync<int>(sql, new 
            {
                name,
                userId,
                createdAt = dateNow,
                externalId
            });

            return new FoodItem()
            {
                Id = id,
                Name = name,
                UserId = userId,
                CreatedAt = dateNow,
                ExternalId = externalId
            };
        }


        public async Task<FoodItem> DeleteAsync(int id, int userId)
        {
            FoodItem? foodItem = await GetByIdAsync(id);

            if (foodItem == null || foodItem.UserId != userId)
            {
                throw new Exception("No food item found to delete");
            }

            string sql = @"DELETE FROM Food_Item
                WHERE id = @id AND user_id = @userId";

            int affected = await _db.ExecuteAsync(sql, new { id, userId });

            if (affected == 0)
            {
                throw new Exception("No food item found to delete");
            }

            return foodItem;
        }


        public async Task<IEnumerable<FoodItem>> GetAllAsync(int userId)
        {
            string sql = @"SELECT id, name, user_id AS UserId, 
                created_at AS CreatedAt, external_id AS ExternalId 
                FROM Food_Item WHERE user_id = @userId";

            return await _db.QueryAsync<FoodItem>(sql, new { userId });
        }


        public async Task<FoodItem?> GetByIdAsync(int id)
        {
            using var db = _dbFactory.CreateConnection();

            string sql = @"SELECT id, name, user_id AS UserId, 
                created_at AS CreatedAt, external_id AS ExternalId 
                FROM Food_Item WHERE id = @id";

            return await db.QuerySingleOrDefaultAsync<FoodItem>(sql, new { id });
        }

        public async Task<IDictionary<int, FoodItem>> GetByIdsAsync(IEnumerable<int> ids, CancellationToken ct)
        {
            using var db = _dbFactory.CreateConnection();
             
            string sql = @"SELECT id, name, user_id AS UserId, 
                           created_at AS CreatedAt, external_id AS ExternalId 
                           FROM Food_Item 
                           WHERE id IN @ids";

            var foods = await db.QueryAsync<FoodItem>(new CommandDefinition(
                sql,
                new { ids },
                cancellationToken: ct
            ));

            return foods.ToDictionary(f => f.Id);
        }

        public async Task<IEnumerable<FoodItem?>> GetByNameAsync(string name, int userId)
        {
            string sql = @"SELECT id, name, user_id AS UserId, 
                created_at AS CreatedAt, external_id AS ExternalId 
                FROM Food_Item WHERE name LIKE '%' + @name + '%' and user_id = @userId";

            return await _db.QueryAsync<FoodItem>(sql, new { name, userId });
        }


        public async Task<FoodItem> UpdateAsync(FoodItem foodItem)
        {
            string sql = @"UPDATE Food_Item 
                SET name = @name, external_id = @externalId, created_at = @createdAt 
                WHERE id = @id AND user_id = @userId";

            foodItem.CreatedAt = DateTime.Now;

            int affected = await _db.ExecuteAsync(sql, new
            {
                id = foodItem.Id,
                name = foodItem.Name,
                externalId = foodItem.ExternalId,
                userId = foodItem.UserId,
                createdAt = foodItem.CreatedAt,
            });

            if (affected == 0)
            {
                throw new Exception($"No food item found with id {foodItem.Id}");
            }

            return foodItem;
        }
    }
}
