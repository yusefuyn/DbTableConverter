using Entities;
using System.Data;

namespace Database.Main
{
    public interface IMainContext
    {

        public string DatabaseType {  get; }
        public string ConnectionString {  get; }
        public IDbConnection Connection { get; }
        public Options options { get; }

        public TableClass GetColumnsByTableName(string TableName);
        public List<string> GetTables();
    }
}
