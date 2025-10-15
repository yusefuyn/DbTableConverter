using Dapper;
using Database.Main;
using Entities;
using MySql.Data.MySqlClient;
using System.Data;

namespace Database.Mysql
{
    public class MysqlContext : IMainContext
    {
        public string DatabaseType { get; private set; }

        public string ConnectionString { get; private set; }

        public MysqlContext(string connectionString, Options options)
        {
            ConnectionString = connectionString;
            DatabaseType = "Mysql";
            if (Connection == null)
                Connection = GetConnection();
            this.options = options;
        }

        public IDbConnection GetConnection()
        {
            return new MySqlConnection(ConnectionString);
        }

        public IDbConnection Connection { get; set; }

        public Options options { get; private set; }

        public TableClass GetColumnsByTableName(string TableName)
        {
            string sql = @"
SELECT 
    C.TABLE_NAME AS OriginalTableName,
    C.COLUMN_NAME AS TableColumnName,
    C.DATA_TYPE AS DataType,
    C.CHARACTER_MAXIMUM_LENGTH AS MaxLength,
    C.IS_NULLABLE AS IsNullable,
    (CASE WHEN C.EXTRA LIKE '%auto_increment%' THEN 1 ELSE 0 END) AS IsIdentity,
    C.COLUMN_DEFAULT AS DefaultValue
FROM INFORMATION_SCHEMA.COLUMNS C
WHERE C.TABLE_SCHEMA = DATABASE()  -- aktif veritabanı
  AND C.TABLE_NAME = '" + TableName.ToString() + @"'
ORDER BY C.TABLE_NAME, C.ORDINAL_POSITION;";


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
            if (dynamic == "int" || dynamic == "integer")
                return ColumnTypeEnum.Integer;
            else if (dynamic == "bigint")
                return ColumnTypeEnum.BigInteger;
            else if (dynamic == "varchar" || dynamic == "char" || dynamic == "text" || dynamic == "longtext" || dynamic == "mediumtext")
                return ColumnTypeEnum.String;
            else if (dynamic == "datetime" || dynamic == "timestamp")
                return ColumnTypeEnum.DateTime;
            else if (dynamic == "date")
                return ColumnTypeEnum.Date;
            else if (dynamic == "decimal" || dynamic == "numeric" || dynamic == "double" || dynamic == "float")
                return ColumnTypeEnum.BigInteger;
            else if (dynamic == "tinyint" || dynamic == "smallint" || dynamic == "mediumint")
                return ColumnTypeEnum.Integer;
            else if (dynamic == "bit" || dynamic == "boolean")
                return ColumnTypeEnum.Boolean;

            return ColumnTypeEnum.String;

        }

        public List<string> GetTables()
        {
            string sql = @"
SELECT 
    TABLE_SCHEMA, 
    TABLE_NAME
FROM INFORMATION_SCHEMA.TABLES
WHERE TABLE_TYPE = 'BASE TABLE'
  AND TABLE_SCHEMA = DATABASE()   -- sadece aktif veritabanını listelemek için (opsiyonel)
ORDER BY TABLE_SCHEMA, TABLE_NAME;";
            ConnectionOpen();
            var r = Connection.Query(sql).ToList();
            ConnectionClose();
            var tableNames = r.Select(t => $"{ (string)t.TABLE_NAME}").ToList();  // string listesi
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
