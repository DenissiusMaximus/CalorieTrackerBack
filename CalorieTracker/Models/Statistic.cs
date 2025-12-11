namespace CalorieTracker.Models;

public class Statistic
{
    public DateTime Date { get; set; }
    public Nutritions Nutritions { get; set; }
    public decimal? CalorieLimit { get; set; }
}