using CalorieTracker.Graphql;
using CalorieTracker.GraphQL.Types;
using CalorieTracker.Models;
using CalorieTracker.Repositories;
using GraphQL;
using GraphQL.Types;

namespace CalorieTracker.GraphQL.Query;

public class StatisticQuery: ObjectGraphType<object>
{
    public StatisticQuery(IStatisticRepository statisticRepository)
    {
        Field<ListGraphType<StatisticType>>("daily")
            .Argument<NonNullGraphType<DateGraphType>>("from")
            .Argument<DateGraphType>("to")
            .ResolveAsync(async context =>
            {
                var userId = context.GetUserId();
                
                var dateFrom = context.GetArgument<DateTime>("from");
                var dateTo = context.GetArgument<DateTime?>("to");
                
                if(dateTo is null) 
                    dateTo = DateTime.Now;

                var res = await statisticRepository.GetByDateRangeAsync(userId, dateFrom, dateTo.Value);

                res?.Sort((a, b) => a.Date.CompareTo(b.Date));
                
                return res;
            });
        
        Field<ListGraphType<StatisticType>>("lastYear")
            .ResolveAsync(async context =>
            {
                var userId = context.GetUserId();

                var res = await statisticRepository.GetByLastYear(userId);
                
                res?.Sort((a, b) => a.Date.CompareTo(b.Date));
                return res;
            });
    }
}