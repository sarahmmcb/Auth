using System.Data.Common;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace AuthDAL.DataAccess;

public interface IDataConnectionFactory
{
    DbConnection CeTrackerSqlConnection();
}
public class DataConnectionFactory : IDataConnectionFactory
{
    private readonly IConfiguration _config;

    public DataConnectionFactory(IConfiguration config)
    {
        _config = config;
    }

    public DbConnection CeTrackerSqlConnection()
    {

        var success = Boolean.TryParse(_config["IsDocker"], out var isDocker);

        if (success)
        {
            return isDocker ? new SqlConnection(_config.GetSection("ConnectionStrings")["Docker"]) :
                new SqlConnection(_config.GetSection("ConnectionStrings")["Default"]);
        }
        else
        {
            throw new ApplicationException("Cannot determine runtime environment for DB connection");
        }
    }
}

