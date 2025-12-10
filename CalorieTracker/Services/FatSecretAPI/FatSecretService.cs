using CalorieTracker.Models;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json.Linq;
using System.Net.Http.Headers;

namespace CalorieTracker.Services.FatSecretAPI
{
    public class FatSecretService
    {
        private readonly FatSecretTokenService _tokenService;
        private readonly HttpClient _httpClient;

        public FatSecretService(FatSecretTokenService tokenService)
        {
            _tokenService = tokenService;
            _httpClient = new HttpClient();
        }

        public async Task<List<FoodItemFullResult>?> SearchFoodByName(string name)
        {
            var json = await SearchByFatSecret(new Dictionary<string, string>
            {
                { "method", "foods.search.v4" },
                { "search_expression", name },
                { "include_food_images", "true" },
                { "format", "json" }
            });

            return json == null ? null : ParseFoodsFromJson(json);
        }

        public async Task<FoodItemFullResult?> SearchFoodById(int id)
        {
            var json = await SearchByFatSecret(new Dictionary<string, string>
            {
                { "method", "food.get.v5" },
                { "food_id", id.ToString() },
                { "format", "json" },
                { "include_food_images", "true" }
            });

            return json == null ? null : ParseFoodFromJson(json);
        }

        public async Task<IEnumerable<RecipeAPI>?> SearchRecipeByName(string name)
        {
            var json = await SearchByFatSecret(new Dictionary<string, string>
            {
                { "method", "recipes.search.v3" },
                { "search_expression", name },
                { "sort_by", "caloriesPerServingAscending" },
                { "format", "json" }
            });

            return json == null ? null : await ParseRecipesFromJson(json);
        }

        public async Task<RecipeAPI?> SearchRecipeById(int id)
        {
            var json = await SearchByFatSecret(new Dictionary<string, string>
            {
                { "method", "recipe.get.v2" },
                { "recipe_id", id.ToString() },
                { "format", "json" }
            });

            return json == null ? null : await ParseRecipeFromJson(json);
        }

        private async Task<string?> SearchByFatSecret(Dictionary<string, string> parameters)
        {
            var accessToken = await _tokenService.Generate();
            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
            var content = new FormUrlEncodedContent(parameters);
            var response = await _httpClient.PostAsync("https://platform.fatsecret.com/rest/server.api", content);
            return response.IsSuccessStatusCode ? await response.Content.ReadAsStringAsync() : null;
        }

        private List<FoodItemFullResult> ParseFoodsFromJson(string json)
        {
            var result = new List<FoodItemFullResult>();
            var foods = JObject.Parse(json)["foods_search"]?["results"]?["food"];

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

        private FoodItemFullResult? ParseFoodFromJson(JToken food)
        {
            var id = Convert.ToInt32(food["food_id"]);
            var foodName = food["food_name"]?.ToString();

            if (foodName == null) return null;

            var servings = food["servings"]?["serving"];
            var serving100g = servings?.FirstOrDefault(s =>
                s["measurement_description"]?.ToString() == "g" &&
                s["number_of_units"]?.ToString() == "100.000");

            if (serving100g == null) return null;

            return new FoodItemFullResult
            {
                FoodItem = new FoodItem
                {
                    Id = id,
                    Name = foodName,
                    CreatedAt = DateTime.Now,
                    ExternalId = id
                },
                Calorie = new Calorie
                {
                    Id = Convert.ToInt32(serving100g["serving_id"]),
                    CalorieAmount = Convert.ToDecimal(serving100g["calories"]),
                    FoodItemId = id
                },
                Nutrient = new Nutrient
                {
                    Id = Convert.ToInt32(serving100g["serving_id"]),
                    Fat = Convert.ToDecimal(serving100g["fat"]),
                    Protein = Convert.ToDecimal(serving100g["protein"]),
                    Carbohydrates = Convert.ToDecimal(serving100g["carbohydrate"]),
                    FoodItemId = id
                }
            };
        }

        private async Task<List<RecipeAPI>> ParseRecipesFromJson(string json)
        {
            var jObj = JObject.Parse(json);
            var recipesArray = jObj["recipes"]?["recipe"]?.ToArray();
            if (recipesArray == null) return new List<RecipeAPI>();

            var tasks = recipesArray.Select(async recipeItem =>
            {
                var recipeId = Convert.ToInt32(recipeItem["recipe_id"]);
                var fullRecipe = await SearchRecipeById(recipeId);
                return fullRecipe;
            });

            var fullRecipes = await Task.WhenAll(tasks);
            return fullRecipes.Where(r => r != null).ToList();
        }

        private async Task<RecipeAPI?> ParseRecipeFromJson(JToken recipeElem)
        {
            var recipeId = recipeElem["recipe_id"]?.ToString();
            var name = recipeElem["recipe_name"]?.ToString();

            if (recipeId == null || name == null) return null;

            var recipe = new RecipeAPI
            {
                Id = int.Parse(recipeId),
                Name = name,
                Description = recipeElem["recipe_description"]?.ToString(),
                CreatedAt = DateTime.Now,
                Ingredients = new List<Ingredient>()
            };

            var ingredientsArray = recipeElem["ingredients"]?["ingredient"];
            if (ingredientsArray != null)
            {
                foreach (var ingredientItem in ingredientsArray)
                {
                    var ingredientId = ingredientItem["food_id"]?.ToString();
                    var ingredientName = ingredientItem["food_name"]?.ToString();
                    if (ingredientId == null || ingredientName == null) continue;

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

                    recipe.Ingredients.Add(ingredient);
                }
            }

            return recipe;
        }

        private async Task<Nutritions?> GetRecipeNutrient(int foodId, int servingId, decimal ingredientNumberOfUnit)
        {
            var json = await SearchByFatSecret(new Dictionary<string, string>
            {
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
            var servings = food?["servings"]?["serving"];
            var serving = servings?.FirstOrDefault(s =>
                s["serving_id"]?.ToString() == servingId.ToString());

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

        private decimal CalcNutrientByUnit(decimal commonNumberOfUnits, decimal ingredientNumberOfUnit, decimal nutrient)
        {
            return nutrient * ingredientNumberOfUnit * 1000 / (commonNumberOfUnits * 1000);
        }
    }
}
    /*public class FatSecretService
    {
        readonly FatSecretTokenService _tokenService;

        public FatSecretService(FatSecretTokenService tokenService)
        {
            _tokenService = tokenService;
        }

        public async Task<List<FoodItemFullResult>?> SearchFoodByName(string name)
        {
            var result = new List<FoodItemFullResult>();
            var json = await SearchByFatSecret(new Dictionary<string, string>() {
                { "method", "foods.search.v4" },
                { "search_expression", name },
                { "include_food_images", "true" },
                { "format", "json" }});

            if (json == null)
            {
                return null;
            }

            var jObj = JObject.Parse(json);

            var foods = jObj["foods_search"]?["results"]?["food"];

            if (foods == null)
            {
                return result;
            }
            foreach (var food in foods)
            {
                var parsed = ParseFoodFromJson(food);
                if (parsed != null)
                {
                    result.Add(parsed);
                }
            }

            return result;
        }

        public async Task<FoodItemFullResult?> SearchFoodById(int id)
        {
            var json = await SearchByFatSecret(new Dictionary<string, string>() {
                { "method", "food.get.v5" },
                { "food_id", id.ToString() },
                { "format", "json" },
                { "include_food_images", "true" }
            });
            if (json == null)
            {
                return null;
            }

            var jObj = JObject.Parse(json);
            var food = jObj["food"];

            if (food == null)
            {
                return null;
            }

            return ParseFoodFromJson(food);
        }

        public async Task<IEnumerable<RecipeAPI?>?> SearchRecipeByName(string name)
        {
            var json = await SearchByFatSecret(new Dictionary<string, string>() {
                { "method", "recipes.search.v3" },
                { "search_expression", name },
                { "sort_by", "caloriesPerServingAscending" },
                { "format", "json" }});

            if (json == null)
            {
                return null;
            }

            var jObj = JObject.Parse(json);

            var recipes = new List<RecipeAPI>();
            var recipesArray = jObj["recipes"]?["recipe"]?.ToArray();

            if (recipesArray == null)
            {
                return recipes;
            }

            var recipeIds = recipesArray.Select(recipeItem => Convert.ToInt32(recipeItem["recipe_id"])).ToList();
            var tasks = recipeIds.Select(async recipeId =>
            {
                var fullRecipe = await SearchRecipeById(recipeId);
                return fullRecipe;
            });
            var fullRecipes = await Task.WhenAll(tasks);
            
            return fullRecipes.Where(r => r != null)?.ToList();
        }

        public async Task<RecipeAPI?> SearchRecipeById(int id)
        {
            var json = await SearchByFatSecret(new Dictionary<string, string>() {
                { "method", "recipe.get.v2" },
                { "recipe_id", id.ToString() },
                { "format", "json" }});

            if (json == null)
            {
                return null;
            }

            var jObj = JObject.Parse(json);

            var recipeElem = jObj["recipe"];
            if (recipeElem == null)
            {
                return null;
            }

            return await ParseRecipeFromJson(recipeElem);
        }

        private FoodItemFullResult? ParseFoodFromJson(JToken food)
        {
            var id = Convert.ToInt32(food["food_id"]);
            var foodName = food["food_name"]?.ToString();
            if (foodName == null)
            {
                return null;
            }
            //var imageUrl = food["food_images"]?["food_image"]?.First?["image_url"]?.ToString();

            var servings = food["servings"]?["serving"];

            JToken? serving100g = null;

            if (servings is JArray)
            {
                serving100g = servings.FirstOrDefault(s =>
                    s["measurement_description"]?.ToString() == "g" &&
                    s["number_of_units"]?.ToString() == "100.000");
            }
            else if (servings is JObject singleServing)
            {
                serving100g = singleServing;
            }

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
        private async Task<Nutritions?> GetRecipeNutrient(int foodId, int servigId, decimal ingredientNumberOfUnit)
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

            JToken? serving100g = null;

            if (servings is JArray)
            {
                serving100g = servings.FirstOrDefault(s =>
                    s["serving_id"]?.ToString() == servigId.ToString());
            }
            else if (servings is JObject singleServing)
            {
                serving100g = singleServing;
            }

            if (serving100g == null)
            {
                return null;
            }

            var commonNumberOfUnits = Convert.ToDecimal(serving100g["number_of_units"]);
            return new Nutritions
            {
                CalorieAmount = CalcNutrientByUnit(commonNumberOfUnits, ingredientNumberOfUnit,
                    Convert.ToDecimal(serving100g["calories"])),
                Fat = CalcNutrientByUnit(commonNumberOfUnits, ingredientNumberOfUnit,
                    Convert.ToDecimal(serving100g["fat"])),
                Protein = CalcNutrientByUnit(commonNumberOfUnits, ingredientNumberOfUnit,
                    Convert.ToDecimal(serving100g["protein"])),
                Carbohydrates = CalcNutrientByUnit(commonNumberOfUnits, ingredientNumberOfUnit,
                    Convert.ToDecimal(serving100g["carbohydrate"]))
            };

        }

        private decimal CalcNutrientByUnit(decimal commonNumberOfUnits,
            decimal ingredientNumberOfUnit, decimal nutrient)
            => nutrient * ingredientNumberOfUnit * 1000 / (commonNumberOfUnits * 1000);

        private async Task<RecipeAPI?> ParseRecipeFromJson(JToken recipeElem)
        {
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


            var ingredientsArray = recipeElem["ingredients"]?["ingredient"];
            if (ingredientsArray != null)
            {
                foreach (var ingredientItem in ingredientsArray)
                {
                    var ingredientId = ingredientItem["food_id"]?.ToString();
                    var ingredientName = ingredientItem["food_name"]?.ToString();
                    if (ingredientId == null || ingredientName == null)
                    {
                        continue;
                    }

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

                    recipe.Ingredients.Add(ingredient);
                }
            }


            return recipe;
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
    }*/

