using Microsoft.Data.SqlClient;

namespace App01.Infrastructure.SQLProviders;

public interface IExecuter
{
    void ExecuteCommand(Action<SqlConnection> task);
    T ExecuteCommand<T>(Func<SqlConnection, T> task);
    T ExecuteMultipleCommand<T>(Func<SqlConnection, T> task);

    T ExecuteCommandInt<T>(Func<SqlConnection, T> task);
    void CloseConnection();
}