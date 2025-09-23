using CalorieTracker.Repositories;
using GraphQL.Types;

namespace CalorieTracker.Graphql;

public partial class CalorieTrackerQuery : ObjectGraphType<Object> 
{
    public void User()
    {
        var repo = new UserRepository(_db);
        
        FieldAsync<StringGraphType>(
            name: "hello",
            resolve: async context =>
            {
                var user = await repo.GetByLogin("user1");
                return user?.Login ?? "User not found";
            }
        );
    }
    
}