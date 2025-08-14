using Microsoft.Data.SqlClient;

namespace App01.Infrastructure.SQLProviders;

public class Executer(
        string connectionString
    ) : IExecuter
{
    private readonly string _connectionString = connectionString;
    private SqlConnection? conn;

    public void CloseConnection()
    {
        if (conn != null && conn.State == ConnectionState.Open)
            conn.Close();
    }

    public void ExecuteCommand(Action<SqlConnection> task)
    {
        conn = CreateConnection();
        conn.Open();
        task(conn);
    }

    public T ExecuteCommand<T>(Func<SqlConnection, T> task)
    {
        conn = CreateConnection();
        conn.Open();

        return task(conn);
    }

    public T ExecuteCommandInt<T>(Func<SqlConnection, T> task)
    {
        conn = CreateConnection();
        conn.Open();
        return task(conn);
    }

    public T ExecuteMultipleCommand<T>(Func<SqlConnection, T> task)
    {
        conn = CreateConnection();
        conn.Open();
        return task(conn);
    }

    private SqlConnection CreateConnection() => new(_connectionString);
}