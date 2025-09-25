using GraphQL.Types;

namespace CalorieTracker.GraphQL.Inputs
{
    public class LoginInputType: InputObjectGraphType
    {
        public LoginInputType()
        {
            Field<NonNullGraphType<StringGraphType>>("login");
            Field<NonNullGraphType<StringGraphType>>("password");
        }
    }
}
