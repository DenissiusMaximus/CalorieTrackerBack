namespace CalorieTracker.Graphql.Types;

public class GraphqlUserContext : Dictionary<string, object>
{
    public int? UserId { get; set; }
}