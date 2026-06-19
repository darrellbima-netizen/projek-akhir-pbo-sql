using System;
using System.Data;
using Npgsql;

namespace CoffeeWMS.Data
{
    public static class DatabaseHelper
    {
        private const string ConnectionString = 
            "Host=localhost;Port=5432;Database=prakasli;Username=postgres;Password=supercoy";

        public static NpgsqlConnection GetConnection()
        {
            return new NpgsqlConnection(ConnectionString);
        }

        public static DataTable ExecuteQuery(string query)
        {
            DataTable dataTable = new DataTable();

            using (var conn = GetConnection())
            {
                conn.Open();

                using (var cmd = new NpgsqlCommand(query, conn))
                using (var adapter = new NpgsqlDataAdapter(cmd))
                {
                    adapter.Fill(dataTable);
                }
            }

            return dataTable;
        }
    }
}