using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities
{
    public class ColumnClass
    {
        public string TableColumnName { get; set; }
        public string ColumnName { get; set; }
        public string InterfaceName { get; set; }
        public ColumnTypeEnum DataType { get; set; }
        public int MaxLength { get; set; }
        public bool IsNullable { get; set; }
        public bool IsIdentity { get; set; }
        public string? DefaultValue { get; set; }
    }

    public enum ColumnTypeEnum { 
        SmallInteger,
        Integer,
        BigInteger,
        String,
        Character,
        Boolean,
        Date,
        Time,
        DateTime,
        Byte,
        Bit,
        Float,
        Double,
        Decimal
    }
}
