using Bseb_Apis.Models;
using Bseb_Apis.ServiceContracts;
using Microsoft.Data.SqlClient;
using System.Data;


namespace Bseb_Apis.Services
{
    public class DatabaseService: IDatabaseService
    {
        private readonly string _connectionString;

        public DatabaseService(string connectionString)
        {
            _connectionString = connectionString;
        }
        public async Task<DataSet> ExecuteStoredProcedureAsync(DbRequest request)
        {
            if (string.IsNullOrWhiteSpace(request?.StoredProcedureName))
                throw new ArgumentException("StoredProcedureName cannot be null or empty.");

            var dataSet = new DataSet();

            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand(request.StoredProcedureName, conn))
            using (var adapter = new SqlDataAdapter(cmd))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                // Add parameters dynamically
                if (request.Parameters != null)
                {
                    foreach (var param in request.Parameters)
                    {
                        cmd.Parameters.AddWithValue(param.Key, param.Value ?? DBNull.Value);
                    }
                }

                await conn.OpenAsync();

                // Fill DataSet asynchronously (SqlDataAdapter.Fill doesn't have async version)
                // So we use DataReader and manually load DataSet tables
                using (var reader = await cmd.ExecuteReaderAsync())
                {
                    int tableIndex = 0;
                    do
                    {
                        var table = new DataTable("Table" + tableIndex++);
                        table.Load(reader);
                        dataSet.Tables.Add(table);
                    } while (!reader.IsClosed && await reader.NextResultAsync());
                }
            }

            return dataSet;
        }
    }
}
