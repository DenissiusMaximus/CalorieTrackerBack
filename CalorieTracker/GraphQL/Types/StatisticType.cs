using CalorieTracker.Models;
using GraphQL.Types;

namespace CalorieTracker.GraphQL.Types;

public class StatisticType : ObjectGraphType<Statistic>
{
    public StatisticType()
    {
        Field(x => x.Date);
        Field<NutritionsType>("nutritions", resolve: context => context.Source.Nutritions);
        Field(x => x.CalorieLimit, nullable: true);
    }
}