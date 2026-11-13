using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities
{
    public class GridColumn
    {
        public string Field { get; set; } = "";
        public int Width { get; set; } = 100;
        public string Filter { get; set; } = "agTextColumnFilter";
        public bool Hide { get; set; } = false;
        public string HeaderName { get; set; } = "";
        //public string? DataType { get; set; } = null;
        //public bool? Sortable { get; set; } = null;
        //public bool? Resizable { get; set; } = null;
    }
}
