using Dapper;
using Database.Main;
using Entities;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Reflection;

namespace Database.Mssql
{
    public class MssqlContext : IMainContext
    {
        public IDbConnection Connection { get; private set; }
        public string DatabaseType { get; private set; }
        public string ConnectionString { get; private set; }
        public Options options { get; private set; }
        public MssqlContext(string ConnectionString, Options options)
        {
            DatabaseType = "Mssql";
            this.ConnectionString = ConnectionString;
            this.options = options;
            if (Connection == null)
                Connection = GetConnection();
        }

        public IDbConnection GetConnection()
        {
            return new SqlConnection(ConnectionString);
        }

        public TableClass GetColumnsByTableName(string TableName)
        {
            string sql = @"
SELECT 
    t.name AS OriginalTableName,
    c.name AS TableColumnName,
    ty.name AS DataType,
    c.max_length AS MaxLength,
    c.is_nullable AS IsNullable,
    c.is_identity AS IsIdentity,
    dc.definition AS DefaultValue
FROM sys.tables t
INNER JOIN sys.columns c ON t.object_id = c.object_id
INNER JOIN sys.types ty ON c.user_type_id = ty.user_type_id
LEFT JOIN sys.default_constraints dc ON c.default_object_id = dc.object_id
WHERE t.name = '" + TableName.ToString() + "' ORDER BY t.name, c.column_id;";


            TableClass table = new TableClass();
            table.TableName = TableName;
            table.OriginalTableName = TableName;
            ConnectionOpen();
            var xx = Connection.Query(sql).ToList();
            table.Columns = new List<ColumnClass>();
            xx.ForEach(dd =>
            {

                table.Columns.Add(new ColumnClass()
                {
                    ColumnName = dd.TableColumnName,
                    DefaultValue = dd.DefaultValue,
                    IsIdentity = dd.IsIdentity,
                    IsNullable = dd.IsNullable,
                    MaxLength = dd.MaxLength,
                    TableColumnName = dd.TableColumnName,
                    DataType = ConvertToType(dd.DataType),
                });

            });
            ConnectionClose();
            return table;
        }

        private ColumnTypeEnum ConvertToType(string dynamic)
        {
            if (dynamic == "int")
                return ColumnTypeEnum.Integer;
            else if (dynamic == "varchar")
                return ColumnTypeEnum.String;

            else if (dynamic == "nvarchar")
                return ColumnTypeEnum.String;

            else if (dynamic == "tinyint")
                return ColumnTypeEnum.Byte;

            else if (dynamic == "float")
                return ColumnTypeEnum.Double;

            else if (dynamic == "real")
                return ColumnTypeEnum.Float;

            else if (dynamic == "decimal" || dynamic == "numeric" || dynamic == "money" || dynamic == "smallmoney")
                return ColumnTypeEnum.Decimal;

            else if (dynamic == "datetime")
                return ColumnTypeEnum.DateTime;

            else if (dynamic == "money")
                return ColumnTypeEnum.BigInteger;

            else if (dynamic == "bit")
                return ColumnTypeEnum.Boolean;

            return ColumnTypeEnum.String;
        }

        public List<string> GetTables()
        {
            string sql = @"
                SELECT TABLE_SCHEMA, TABLE_NAME
                FROM INFORMATION_SCHEMA.TABLES
                WHERE TABLE_TYPE = 'BASE TABLE'
                ORDER BY TABLE_SCHEMA, TABLE_NAME;";
            ConnectionOpen();
            var r = Connection.Query(sql).ToList();
            ConnectionClose();
            var tableNames = r.Select(t => $"{(string)t.TABLE_NAME}").ToList();  // string listesi
            return tableNames;
        }
        private void ConnectionOpen()
        {
            if (Connection.State != ConnectionState.Open)
            {
                Connection.Open();
            }
        }

        private void ConnectionClose()
        {
            if (Connection.State != ConnectionState.Closed)
            {
                Connection.Close();
            }
        }
    }
}
