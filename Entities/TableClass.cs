namespace Entities
{
    public class TableClass
    {
        public string OriginalTableName { get; set; }
        public string TableName { get; set; }
        public List<ColumnClass> Columns { get; set; }
    }
}
