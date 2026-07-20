using Microsoft.Data.SqlClient;
using PublishingHouse.Tests.configuration;
using System.Data;


namespace PublishingHouse.Tests.database;

internal static class DatabaseHelper
{
    public static void ClearDatabase()
    {
        using var connection = GetOpenConnection();
        var command = new SqlCommand("sp_ClearDatabase", connection);
        command.CommandType = CommandType.StoredProcedure;
        command.ExecuteNonQuery();
    }

    public static void SeedDatabase()
    {
        using var connection = GetOpenConnection();
        var command = new SqlCommand("sp_SeedDatabase", connection);
        command.CommandType = CommandType.StoredProcedure;
        command.ExecuteNonQuery();
    }

    private static SqlConnection GetOpenConnection()
    {
        var connection = new SqlConnection(ConfigurationManager.ConnectionString);
        connection.Open();
        return connection;
    }
}
