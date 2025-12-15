using CalorieTracker.Models;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json.Linq;
using System.Net.Http.Headers;

namespace CalorieTracker.Services.FatSecretAPI
{
    public class FatSecretService
    {
        readonly FatSecretTokenService _tokenService;

        public FatSecretService(FatSecretTokenService tokenService)
        {
            _tokenService = tokenService;
        }

        public async Task<List<FoodItemFullResult>?> SearchFoodByName(string name)
        {
            var json = await SearchByFatSecret(new Dictionary<string, string>() {
                { "method", "foods.search.v4" },
                { "search_expression", name },
                { "include_food_images", "true" },
                //{ "max_results", "5" },
                { "format", "json" }});

            return json == null ? null : ParseFoodsFromJson(json);
        }

        public async Task<FoodItemFullResult?> SearchFoodById(int id)
        {
            var json = await SearchByFatSecret(new Dictionary<string, string>() {
                { "method", "food.get.v5" },
                { "food_id", id.ToString() },
                { "format", "json" },
                { "include_food_images", "true" }
            });

            return json == null ? null : ParseFoodFromJson(JObject.Parse(json)?["food"]);
        }

        public async Task<IEnumerable<RecipeAPI?>?> SearchRecipeByName(string name)
        {
            var json = await SearchByFatSecret(new Dictionary<string, string>() {
                { "method", "recipes.search.v3" },
                { "search_expression", name },
                { "sort_by", "caloriesPerServingAscending" },
                //{ "max_results", "5" },
                { "format", "json" }});

            return json == null ? null : await GetFullRecipes(json);
        }

        private async Task<IEnumerable<RecipeAPI?>?> GetFullRecipes(string json)
        {
            var jObj = JObject.Parse(json);
            var recipeItems = jObj["recipes"]?["recipe"]?.ToArray();

            if (recipeItems == null)
            {
                return new List<RecipeAPI>();
            }

            var recipeIds = recipeItems.Select(item => Convert.ToInt32(item["recipe_id"])).ToList();
            var tasks = recipeIds.Select(async id => await SearchRecipeById(id));

            var fullRecipes = await Task.WhenAll(tasks);
            return fullRecipes.Where(r => r != null).ToList();
        }

        public async Task<RecipeAPI?> SearchRecipeById(int id)
        {
            var json = await SearchByFatSecret(new Dictionary<string, string>() {
                { "method", "recipe.get.v2" },
                { "recipe_id", id.ToString() },
                { "format", "json" }});

            return json == null ? null : await ParseRecipeFromJson(JObject.Parse(json)?["recipe"]);
        }

        private List<FoodItemFullResult> ParseFoodsFromJson(string json)
        {
            var result = new List<FoodItemFullResult>();
            var jObj = JObject.Parse(json);
            var foods = jObj["foods_search"]?["results"]?["food"];

            if (foods != null)
            {
                foreach (var food in foods)
                {
                    var parsed = ParseFoodFromJson(food);
                    if (parsed != null)
                    {
                        result.Add(parsed);
                    }
                }
            }

            return result;
        }

        private FoodItemFullResult? ParseFoodFromJson(JToken? food)
        {
            if (food == null)
            {
                return null;
            }

            var id = Convert.ToInt32(food["food_id"]);
            var foodName = food["food_name"]?.ToString();
            if (foodName == null)
            {
                return null;
            }

            var servings = food["servings"]?["serving"];
            var serving100g = servings != null ? FindServing100g(servings) : null;
            if (serving100g == null)
            {
                return null;
            }

            return new FoodItemFullResult
            {
                FoodItem = new FoodItem()
                {
                    Id = id,
                    Name = foodName,
                    CreatedAt = DateTime.Now,
                    ExternalId = id
                },
                Calorie = new Calorie()
                {
                    Id = Convert.ToInt32(serving100g["serving_id"]),
                    CalorieAmount = Convert.ToDecimal(serving100g["calories"]),
                    FoodItemId = id
                },
                Nutrient = new Nutrient()
                {
                    Id = Convert.ToInt32(serving100g["serving_id"]),
                    Fat = Convert.ToDecimal(serving100g["fat"]),
                    Protein = Convert.ToDecimal(serving100g["protein"]),
                    Carbohydrates = Convert.ToDecimal(serving100g["carbohydrate"]),
                    FoodItemId = id
                }
            };
        }

        private async Task<Nutritions?> GetRecipeNutrient(int foodId, int servingId, decimal ingredientNumberOfUnit)
        {
            var json = await SearchByFatSecret(new Dictionary<string, string>() {
                { "method", "food.get.v5" },
                { "food_id", foodId.ToString() },
                { "format", "json" },
                { "include_food_images", "true" }
            });

            if (json == null)
            {
                return null;
            }

            var food = JObject.Parse(json)["food"];
            if (food == null)
            {
                return null;
            }


            var servings = food["servings"]?["serving"];
            var serving = servings != null ? FindServingById(servings, servingId) : null;

            if (serving == null)
            {
                return null;
            }

            var commonNumberOfUnits = Convert.ToDecimal(serving["number_of_units"]);
            return new Nutritions
            {
                CalorieAmount = CalcNutrientByUnit(commonNumberOfUnits, ingredientNumberOfUnit,
                    Convert.ToDecimal(serving["calories"])),
                Fat = CalcNutrientByUnit(commonNumberOfUnits, ingredientNumberOfUnit,
                    Convert.ToDecimal(serving["fat"])),
                Protein = CalcNutrientByUnit(commonNumberOfUnits, ingredientNumberOfUnit,
                    Convert.ToDecimal(serving["protein"])),
                Carbohydrates = CalcNutrientByUnit(commonNumberOfUnits, ingredientNumberOfUnit,
                    Convert.ToDecimal(serving["carbohydrate"]))
            };

        }

        private JToken? FindServing100g(JToken servings)
        {
            if (servings is JArray)
            {
                return servings.FirstOrDefault(s => s["measurement_description"]?.ToString() == "g" &&
                                                     s["number_of_units"]?.ToString() == "100.000");
            }

            return servings is JObject singleServing ? singleServing : null;
        }

        private JToken? FindServingById(JToken servings, int servingId)
        {
            if (servings is JArray)
            {
                return servings.FirstOrDefault(s => s["serving_id"]?.ToString() == servingId.ToString());
            }

            return servings is JObject singleServing ? singleServing : null;
        }

        private decimal CalcNutrientByUnit(decimal commonNumberOfUnits,
            decimal ingredientNumberOfUnit, decimal nutrient)
            => nutrient * ingredientNumberOfUnit * 1000 / (commonNumberOfUnits * 1000);

        private async Task<RecipeAPI?> ParseRecipeFromJson(JToken? recipeElem)
        {
            if (recipeElem == null)
            {
                return null;
            }
            var recipeId = recipeElem["recipe_id"]?.ToString();
            var name = recipeElem["recipe_name"]?.ToString();
            if (recipeId == null || name == null)
            {
                return null;
            }

            var recipe = new RecipeAPI
            {
                Id = int.Parse(recipeId),
                Name = name,
                Description = recipeElem["recipe_description"]?.ToString(),
                CreatedAt = DateTime.Now,
                Ingredients = new List<Ingredient>(),
            };

            await AddIngredientsToRecipe(recipeElem, recipe);

            return recipe;
        }

        private async Task AddIngredientsToRecipe(JToken recipeElem, RecipeAPI recipe)
        {
            var ingredientsArray = recipeElem["ingredients"]?["ingredient"];
            if (ingredientsArray == null)
            {
                return;
            }

            foreach (var ingredientItem in ingredientsArray)
            {
                var ingredient = await ParseIngredient(ingredientItem, recipe);
                if (ingredient != null)
                {
                    recipe.Ingredients.Add(ingredient);
                }
            }
        }

        private async Task<Ingredient?> ParseIngredient(JToken ingredientItem, RecipeAPI recipe)
        {
            var ingredientId = ingredientItem["food_id"]?.ToString();
            var ingredientName = ingredientItem["food_name"]?.ToString();
            if (ingredientId == null || ingredientName == null) return null;

            var ingredient = new Ingredient
            {
                Id = int.Parse(ingredientId),
                RecipeId = recipe.Id,
                FoodItemId = int.Parse(ingredientId),
                WeightGrams = 0,
                FoodItem = new FoodItem
                {
                    Id = int.Parse(ingredientId),
                    Name = ingredientName,
                    CreatedAt = DateTime.Now,
                    ExternalId = int.Parse(ingredientId)
                }
            };

            var servingId = ingredientItem["serving_id"]?.ToString();
            if (servingId != null)
            {
                var nutritions = await GetRecipeNutrient(ingredient.Id, Convert.ToInt32(servingId),
                    Convert.ToDecimal(ingredientItem["number_of_units"]));

                if (recipe.Nutritions != null && nutritions != null)
                {
                    recipe.Nutritions.CalorieAmount += nutritions.CalorieAmount;
                    recipe.Nutritions.Fat += nutritions.Fat;
                    recipe.Nutritions.Protein += nutritions.Protein;
                    recipe.Nutritions.Carbohydrates += nutritions.Carbohydrates;
                }
                else
                {
                    recipe.Nutritions = nutritions;
                }
            }

            return ingredient;
        }

        private async Task<string?> SearchByFatSecret(Dictionary<string, string> parameters)
        {
            var accessToken = await _tokenService.Generate();

            using var client = new HttpClient();

            client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", accessToken);

            var url = "https://platform.fatsecret.com/rest/server.api";

            var content = new FormUrlEncodedContent(parameters);

            var response = await client.PostAsync(url, content);
            if (!response.IsSuccessStatusCode)
            {
                return null;
            }

            var json = await response.Content.ReadAsStringAsync();

            return json;
        }
    }
}
