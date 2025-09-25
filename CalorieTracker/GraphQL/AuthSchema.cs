using GraphQL.Types;

namespace CalorieTracker.GraphQL
{
    public class AuthSchema: Schema
    {
        public AuthSchema(IServiceProvider provider) : base(provider)
        {
            Query = provider.GetRequiredService<AuthQuery>();
            Mutation = provider.GetRequiredService<AuthMutation>();
        }
    }
}
