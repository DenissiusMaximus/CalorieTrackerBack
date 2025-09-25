using CalorieTracker.GraphQL.Inputs;
using CalorieTracker.GraphQL.Types;
using CalorieTracker.Repositories;
using CalorieTracker.Services;
using GraphQL;
using GraphQL.Types;

namespace CalorieTracker.GraphQL
{
    public class AuthMutation : ObjectGraphType
    {
        public AuthMutation(UserRepository userRepository, JwtService jwtService) 
        {
            Field<UserType>("login").Argument<NonNullGraphType<LoginInputType>>("creds").ResolveAsync(async context =>
            {
                var creds = context.GetArgument<LoginType>("creds");

                var user = await userRepository.ValidateUser(creds.Login, creds.Password);

                if (user == null)
                    throw new ExecutionError("Invalid credentials");

                var token = jwtService.GenerateToken(user);

                var userContext = context.UserContext as AuthUserContext;

                userContext.ResponseCookies.Append("jwt", token, new CookieOptions
                {
                    HttpOnly = true,
                    Secure = true,
                    SameSite = SameSiteMode.Strict,
                    Expires = DateTimeOffset.UtcNow.AddDays(7)
                });

                return user;
            });

            Field<BooleanGraphType>("logout").Authorize().Resolve(context =>
            {
                var userContext = context.UserContext as AuthUserContext;
                userContext.ResponseCookies.Delete("jwt");
                return true;
            });

            Field<UserType>("register").Argument<NonNullGraphType<LoginInputType>>("creds").ResolveAsync(async context =>
            {
                var creds = context.GetArgument<RegisterType>("creds");

                var user = await userRepository.CreateUser(creds.Login, creds.Password);

                var token = jwtService.GenerateToken(user);

                var userContext = context.UserContext as AuthUserContext;

                userContext.ResponseCookies.Append("jwt", token, new CookieOptions
                {
                    HttpOnly = true,
                    Secure = true,
                    SameSite = SameSiteMode.Strict,
                    Expires = DateTimeOffset.UtcNow.AddDays(7)
                });

                return user;
            });
        }
    }
}
