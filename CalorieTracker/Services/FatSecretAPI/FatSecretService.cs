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


        public async Task<List<SearchFood>> SearchFood(string name)
        {
            var result = new List<SearchFood>();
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
                    continue;
                }

                result.Add(new SearchFood
                {
                    Id = id,
                    FoodName = foodName,
                    ImageUrl = imageUrl,
                    CalorieAmount = Convert.ToDecimal(serving100g["calories"])
                });
            }
            return result;
        }


        public async Task<string?> SearchFood(int id)
        {
            return await SearchByFatSecret(new Dictionary<string, string>() {
                { "method", "food.get.v5" },
                { "food_id", id.ToString() },
                { "format", "json" }});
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
