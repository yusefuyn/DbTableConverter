using Dapper;
using Database.Main;
using Entities;
using Microsoft.Data.Sqlite;
using System.ComponentModel.DataAnnotations;
using System.Data;

namespace Database.Sqlite
{
    public class SqliteContext : IMainContext
    {
        public string DatabaseType { get; private set; }
        public IDbConnection Connection { get; private set; }
        public string ConnectionString { get; private set; }
        public Options options { get; private set; }

        public SqliteContext(string ConnectionSting, Options options)
        {
            DatabaseType = "Sqlite";
            ConnectionString = ConnectionSting;
            this.options = options;
            if (Connection == null)
                Connection = GetConnection();
        }

        private IDbConnection GetConnection()
        {
            return new SqliteConnection(ConnectionString);
        }

        public TableClass GetColumnsByTableName(string TableName)
        {
            string sql = "PRAGMA table_info('" + TableName.ToString() + "');";

            TableClass table = new TableClass();
            table.TableName = TableName;
            table.OriginalTableName = TableName;
            ConnectionOpen();
            var xx = Connection.Query(sql).ToList();
            table.Columns = new List<ColumnClass>();
            xx.ForEach(dd =>
            {

                var r = new ColumnClass();
                r.ColumnName = dd.name;
                r.DefaultValue = dd.dflt_value;
                r.IsIdentity = dd.pk == 1 ? true:false;
                r.IsNullable = dd.notnull == 1 ? true : false;
                r.MaxLength = 999;
                r.TableColumnName = dd.name;
                r.DataType = ConvertToType(dd.type);

                table.Columns.Add(r);

            });
            ConnectionClose();
            return table;
        }

        private ColumnTypeEnum ConvertToType(string dynamic)
        {
            dynamic = dynamic.ToLowerInvariant();

            if (dynamic.Contains("int"))              // INTEGER, BIGINT, SMALLINT
                return ColumnTypeEnum.Integer;
            else if (dynamic == "real" || dynamic == "double" || dynamic == "float" || dynamic == "numeric" || dynamic == "decimal")
                return ColumnTypeEnum.BigInteger;    // sayısal tipler
            else if (dynamic == "text" || dynamic.Contains("char") || dynamic == "varchar")
                return ColumnTypeEnum.String;
            else if (dynamic == "blob")
                return ColumnTypeEnum.SmallInteger;  // binary için (opsiyonel)
            else if (dynamic == "boolean")
                return ColumnTypeEnum.Boolean;
            else if (dynamic == "date" || dynamic.Contains("time"))
                return ColumnTypeEnum.DateTime;

            return ColumnTypeEnum.String;
        }


        public List<string> GetTables()
        {
            string sql = @"
SELECT 
    'main' AS table_schema,
    name AS table_name
FROM sqlite_master
WHERE type = 'table'
  AND name NOT LIKE 'sqlite_%'   -- sistem tablolarını hariç tut
ORDER BY table_schema, table_name;
";

            ConnectionOpen();
            var r = Connection.Query(sql).ToList();
            ConnectionClose();
            var tableNames = r.Select(t => $"{(string)t.table_name}").ToList();  // string listesi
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
