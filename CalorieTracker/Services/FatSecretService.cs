using GraphQLParser;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Headers;
using System.Reflection;

namespace CalorieTracker.Services
{
    public class FatSecretService
    {
        readonly FatSecretTokenService _tokenService;

        public FatSecretService(FatSecretTokenService tokenService)
        {
            _tokenService = tokenService;
        }


        public async Task<string?> SearchFood(string name)
        {
            return await SearchByFatSecret(new Dictionary<string, string>() {
                { "method", "foods.search.v4" },
                { "search_expression", name },
                { "include_food_images", "true" },
                { "format", "json" }});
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
