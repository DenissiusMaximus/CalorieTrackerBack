using CalorieTracker.Models;

namespace CalorieTracker.Repositories
{
    public interface IFoodItemFullRepository
    {
        public Task<FoodItemFullResult> CreateAsync(FoodItemFull param);
    }
}
