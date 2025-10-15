using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities
{
    public class Options
    {

        public bool AllFeaturesIsNullable { get; set; }
        public bool MaximumMinimumActive { get; set; }
        public List<string> UsingsName { get; set; }
        public List<string> Attributes { get; set; }
        public string NameSpace { get; set; }
    }
}
