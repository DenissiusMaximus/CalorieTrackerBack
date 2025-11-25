using CalorieTracker.Graphql;
using CalorieTracker.GraphQL.Types;
using CalorieTracker.Models;
using GraphQL;
using GraphQL.Types;

namespace CalorieTracker.GraphQL.Query;

public class StatisticQuery : ObjectGraphType<object>
{
    public StatisticQuery()
    {
        Field<ListGraphType<StatisticType>>("statistic")
            .Argument<NonNullGraphType<DateGraphType>>("from")
            .Argument<DateGraphType>("to")
            .ResolveAsync(async context =>
            {
                var dateFrom = context.GetArgument<DateTime>("from");
                var dateTo = context.GetArgument<DateTime?>("to");
                
                var datesList = new List<DateTime>();

                for (DateTime i = dateFrom; i <= dateTo; i = i.AddDays(1))
                {
                    datesList.Add(i);
                }
                
                var stats = new List<Statistic>();

                foreach (var date in datesList)
                {
                    stats.Add(new Statistic
                    {
                        Date = date,
                        Nutritions = new Nutritions
                        {
                            CalorieAmount = Random.Shared.Next(1000, 2000),
                            Carbohydrates = Random.Shared.Next(100, 200),
                            Fat = Random.Shared.Next(10, 200),
                            Protein = Random.Shared.Next(10, 200)
                        }
                    });
                }
                
                
                return stats;
            });
    }
}