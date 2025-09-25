using CalorieTracker.Graphql.Types;
using GraphQL.Types;

namespace CalorieTracker.Graphql
{
    public class Query : ObjectGraphType
    {
        public Query() {

            Field<BooleanGraphType>("s")
                .Resolve(r => r);
        }
    }
}
