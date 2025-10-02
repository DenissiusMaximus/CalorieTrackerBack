using System.Data;
using CalorieTracker.Repositories;
using GraphQL.Types;

namespace CalorieTracker.Graphql;

public partial class UserQuery : ObjectGraphType<Object> 
{
    public UserQuery(IDbConnection db)
    {
        var repo = new UserRepository(db);
        
    }
    
}