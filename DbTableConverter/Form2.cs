using Database.Mssql;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DbTableConverter
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }
        MssqlContext context;
        
        private async void button2_Click(object? sender, EventArgs e)
        {
            string c = await SqlColumnExporter.GetColumnsJson(txtConnectionString.Text,clbTable.Text);
            richTextBox1.Text = c;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            context = new MssqlContext(txtConnectionString.Text, new Entities.Options() { });
            List<string> tables = context.GetTables().ToList();
            clbTable.Items.Clear();
            clbTable.Items.AddRange(tables.ToArray());
        }
    }
}
