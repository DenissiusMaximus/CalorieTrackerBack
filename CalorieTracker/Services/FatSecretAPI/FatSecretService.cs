using CalorieTracker.Models;
using GraphQLParser;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json.Linq;
using System.Net.Http.Headers;
using System.Reflection;

namespace CalorieTracker.Services.FatSecretAPI
{
    public class FatSecretService
    {
        readonly FatSecretTokenService _tokenService;

        public FatSecretService(FatSecretTokenService tokenService)
        {
            _tokenService = tokenService;
        }


        public async Task<List<FoodAPI>> SearchFoodByName(string name)
        {
            var result = new List<FoodAPI>();
            var json = await SearchByFatSecret(new Dictionary<string, string>() {
                { "method", "foods.search.v4" },
                { "search_expression", name },
                { "include_food_images", "true" },
                { "format", "json" }});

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


        public async Task<FoodAPI?> SearchFoodById(int id)
        {
            var json = await SearchByFatSecret(new Dictionary<string, string>() {
                { "method", "food.get.v5" },
                { "food_id", id.ToString() },
                { "format", "json" },
                { "include_food_images", "true" }
            });

            var jObj = JObject.Parse(json);
            var food = jObj["food"];

            if (food == null)
            {
                return null;
            }

            return ParseFoodFromJson(food);
        }


        private FoodAPI? ParseFoodFromJson(JToken food)
        {
            var id = Convert.ToInt32(food["food_id"]);
            var foodName = food["food_name"]?.ToString();
            var imageUrl = food["food_images"]?["food_image"]?.First?["image_url"]?.ToString();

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

            return new FoodAPI
            {
                Id = id,
                FoodName = foodName,
                ImageUrl = imageUrl,
                CalorieAmount = Convert.ToDecimal(serving100g["calories"])
            };
        }


        public async Task<string?> SearchRecipe(string name)
        {
            return await SearchByFatSecret(new Dictionary<string, string>() {
                { "method", "recipes.search.v3" },
                { "recipe_name", name },
                { "sort_by", "caloriesPerServingAscending" },
                { "format", "json" }});
        }


        public async Task<string?> SearchRecipe(int id)
        {
            return await SearchByFatSecret(new Dictionary<string, string>() {
                { "method", "recipe.get.v2" },
                { "recipe_id", id.ToString() },
                { "format", "json" }});

            /*var json =*/

            /*var jObj = JObject.Parse(json);
            var recipe = jObj["recipe"];
            if (recipe == null)
            {
                return null;
            }
            //var id = Convert.ToInt32(food["food_id"]);
            var foodName = recipe["recipe_name"]?.ToString();
            var recipeDescription = recipe["recipe_description"]?.ToString();
            var imageUrl = recipe["recipe_images"]?["recipe_image"]?.First?.ToString();

            var serving = recipe["serving_sizes"]?["serving"];

            decimal? calories = null;
            if (serving != null)
            {
                calories = Convert.ToDecimal(serving["calories"]);
            }

            var ingredientNames = new List<string>();
            var ingredients = recipe["ingredients"]?["ingredient"];
            */
            /*Console.Write(ingredients);*//*
            if (ingredients is JArray ingArray)
            {
                foreach (var ing in ingArray)
                {
                    var name = ing["food_name"]?.ToString();
                    if (!string.IsNullOrWhiteSpace(name))
                        ingredientNames.Add(name);
                }
            }
            else if (ingredients is JObject ingObj)
            {
                var name = ingObj["food_name"]?.ToString();
                if (!string.IsNullOrWhiteSpace(name))
                    ingredientNames.Add(name);
            }
            return "";
*/
            /*return new SearchFood
            {
                Id = id,
                FoodName = foodName,
                ImageUrl = imageUrl,
                CalorieAmount = Convert.ToDecimal(serving100g["calories"])
            }*/
            ;
            /*return await SearchByFatSecret(new Dictionary<string, string>() {
                { "method", "recipe.get.v2" },
                { "recipe_id", id.ToString() },
                { "format", "json" }});*/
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
