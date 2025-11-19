using System.Data;

namespace CalorieTracker.Data
{
    public interface IDbConnectionFactory
    {
        IDbConnection CreateConnection();
    }
}
