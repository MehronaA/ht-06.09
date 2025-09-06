using System;
using Npgsql;

namespace OnlineStore.Infrastructure.Data;

public class DataContext
{
    private const string ConnectionString = "Server=localhost;Database=OnlineStore;Port=5432;Username=postgres;Password=m.613524;";

    public NpgsqlConnection GetConnection()
    {
        return new NpgsqlConnection(ConnectionString);
    }
}
