using Entities;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Database.Mssql
{
    public static class SqlColumnExporter
    {
        public static async Task<string> GetColumnsJson(
            string connectionString,
            string tableName,
            string? schemaName = "dbo")
        {
            var columns = new List<GridColumn>();

            const string sql = """
            SELECT
                COLUMN_NAME,
                DATA_TYPE,
                CHARACTER_MAXIMUM_LENGTH
            FROM INFORMATION_SCHEMA.COLUMNS
            WHERE TABLE_NAME = @TableName
              AND TABLE_SCHEMA = @SchemaName
            ORDER BY ORDINAL_POSITION
            """;

            await using var connection = new SqlConnection(connectionString);
            await connection.OpenAsync();

            await using var command = new SqlCommand(sql, connection);

            command.Parameters.AddWithValue("@TableName", tableName);
            command.Parameters.AddWithValue("@SchemaName", schemaName ?? "dbo");

            await using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                string name = reader.GetString(0);
                string dataType = reader.GetString(1).ToLowerInvariant();

                columns.Add(new GridColumn
                {
                    Field = name,
                    HeaderName = GetHeaderName(name),
                    //DataType = dataType,
                    Filter = GetFilter(dataType),
                    Width = GetWidth(dataType),
                    Hide = false,
                    //Sortable = true,
                    //Resizable = true
                });
            }

            return JsonSerializer.Serialize(columns, new JsonSerializerOptions
            {
                WriteIndented = true
            });
        }

        private static string GetFilter(string dataType)
        {
            return dataType switch
            {
                "int" or "bigint" or "smallint" or "tinyint"
                or "decimal" or "numeric" or "money" or "smallmoney"
                or "float" or "real"
                    => "agNumberColumnFilter",

                "date" or "datetime" or "datetime2"
                or "smalldatetime" or "datetimeoffset" or "time"
                    => "agDateColumnFilter",

                "bit" => "agSetColumnFilter",

                _ => "agTextColumnFilter"
            };
        }

        private static int GetWidth(string dataType)
        {
            return dataType switch
            {
                "bit" => 80,

                "int" or "smallint" or "tinyint" => 110,

                "bigint" or "decimal" or "numeric"
                or "money" or "smallmoney" or "float" or "real"
                    => 130,

                "date" or "datetime" or "datetime2"
                or "smalldatetime" or "datetimeoffset" or "time"
                    => 150,

                _ => 150
            };
        }

        private static string GetHeaderName(string columnName)
        {
            return char.ToUpperInvariant(columnName[0]) + columnName[1..].ToLowerInvariant();
        }
    }
}
