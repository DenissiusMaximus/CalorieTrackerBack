using System.Data;
using GraphQL.Types;

namespace CalorieTracker.Graphql;

public partial class CalorieTrackerQuery : ObjectGraphType<Object> 
{
    private readonly IDbConnection _db;
    
    public CalorieTrackerQuery(IDbConnection db)
    {
        _db = db;
        
        User();
    }
    
}