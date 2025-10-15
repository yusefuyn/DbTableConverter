using Dapper;
using Database.Main;
using Entities;
using Npgsql;
using System.Data;

namespace Database.Postgresql
{
    public class PostgresqlContext : IMainContext
    {
        public string DatabaseType { get; private set; }
        public IDbConnection Connection { get; private set; }
        public string ConnectionString { get; private set; }
        public Options options { get; private set; }    

        public PostgresqlContext(string ConnectionSting, Options options)
        {
            DatabaseType = "Postgresql";
            ConnectionString = ConnectionSting;
            this.options = options;
            if (Connection == null)
                Connection = GetConnection();
        }

        private IDbConnection GetConnection()
        {
            return new NpgsqlConnection(ConnectionString);
        }

        public TableClass GetColumnsByTableName(string TableName)
        {
            string sql = @"
SELECT 
    c.table_name AS OriginalTableName,
    c.column_name AS TableColumnName,
    c.data_type AS DataType,
    c.character_maximum_length AS MaxLength,
    c.is_nullable AS IsNullable,
    (CASE 
        WHEN c.column_default LIKE 'nextval%' THEN 1 
        ELSE 0 
     END) AS IsIdentity,
    c.column_default AS DefaultValue
FROM information_schema.columns c
WHERE c.table_schema = 'public'            -- şema adı (genelde 'public')
  AND c.table_name = '" + TableName.ToString() + @"'
ORDER BY c.table_name, c.ordinal_position;
";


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
            dynamic = dynamic.ToLowerInvariant();

            if (dynamic == "int" || dynamic == "integer" || dynamic == "int4")
                return ColumnTypeEnum.Integer;
            else if (dynamic == "bigint" || dynamic == "int8")
                return ColumnTypeEnum.BigInteger;
            else if (dynamic == "smallint" || dynamic == "int2")
                return ColumnTypeEnum.Integer;
            else if (dynamic == "varchar" || dynamic == "character varying" ||
                     dynamic == "char" || dynamic == "character" ||
                     dynamic == "text")
                return ColumnTypeEnum.String;
            else if (dynamic == "timestamp" || dynamic == "timestamp without time zone" ||
                     dynamic == "timestamp with time zone")
                return ColumnTypeEnum.DateTime;
            else if (dynamic == "date")
                return ColumnTypeEnum.Date;
            else if (dynamic == "decimal" || dynamic == "numeric" ||
                     dynamic == "real" || dynamic == "double precision")
                return ColumnTypeEnum.BigInteger;
            else if (dynamic == "boolean" || dynamic == "bool")
                return ColumnTypeEnum.Boolean;
            else if (dynamic == "bytea")
                return ColumnTypeEnum.SmallInteger;

            return ColumnTypeEnum.String;
        }

        public List<string> GetTables()
        {
            string sql = @"
SELECT 
    table_schema, 
    table_name
FROM information_schema.tables
WHERE table_type = 'BASE TABLE'
  AND table_schema = 'public'
ORDER BY table_schema, table_name;";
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
