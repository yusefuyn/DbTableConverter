using Dapper;
using Microsoft.Data.SqlClient;
using Npgsql;
using System.Data;
using Entities;
using Database.Main;
using Database.Mssql;
using Database.Postgresql;
using Language.Main;
using Language.CSharp;
using Database.Mysql;
using Database.Sqlite;

namespace DbTableConverter
{
    public partial class Form1 : Form
    {
        IMainContext context;
        ILanguageConverter converter;
        Options options;

        public Form1()
        {
            InitializeComponent();
            rtbLogs.Font = new Font("Consolas", 10);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            options = new Options()
            {
                AllFeaturesIsNullable = cbAllFeatureNullable.Checked,
                Attributes = new List<string>() { },
                MaximumMinimumActive = cbMaxMinActive.Checked,
                NameSpace = txtClassesNamespace.Text,
                UsingsName = new List<string>(),
            };
            GetConnection(options);
            clbTable.Items.Clear();
            var r = GetAllTableNames().ToList();


            r.ForEach(x =>
            {
                clbTable.Items.Add(x);
            });
        }



        public IEnumerable<string> GetAllTableNames()
        {
            var r = context.GetTables();
            AddLogs($"{r.Count} adet tablo bulundu !");
            return r;
        }

        public void GetConnection(Options options)
        {
            if (rbMssql.Checked)
            {
                AddLogs("Database türü Mssql olarak ayarlandý !");
                context = new MssqlContext(txtConnectionString.Text, options);
            }
            else if (rbPostgresql.Checked)
            {
                AddLogs("Database türü PostgreSql olarak ayarlandý !");
                context = new PostgresqlContext(txtConnectionString.Text, options);
            }
            else if (rbMysql.Checked)
            {
                AddLogs("Database türü Mysql olarak ayarlandý !");
                context = new MysqlContext(txtConnectionString.Text, options);
            }

            else if (rbSqlite.Checked)
            {
                AddLogs("Database türü Sqlite olarak ayarlandý !");
                context = new SqliteContext(txtConnectionString.Text, options);
            }
            else
            {
                AddLogs("Sadece Mssql ,Postgresql ,Mysql ,Sqlite kullanýlabilir !");
            }
        }

        private void AddLogs(string st)
        {
            rtbLogs.Text += DateTime.Now.ToString("HH:mm:ss") + " : " + st + Environment.NewLine;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (clbTable.Items.Count == 0)
            {
                MessageBox.Show("HÝç item yok abartma sende 0_o", "Yaw", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            for (int i = 0; i < clbTable.Items.Count; i++)
            {
                bool isChecked = clbTable.GetItemChecked(i);
                clbTable.SetItemChecked(i, !isChecked);
            }

        }

        private void button3_Click(object sender, EventArgs e)
        {
            FolderBrowserDialog fbd = new FolderBrowserDialog();
            if (fbd.ShowDialog() == DialogResult.OK)
            {
                string folderPath = fbd.SelectedPath;
                AddLogs($"Klasör seçildi : {folderPath}");
                lblFolderPath.Text = folderPath;
            }
            else
            {
                AddLogs("Klasör seçilmedi !");
            }
        }

        private void Create()
        {
            for (int i = 0; i < clbTable.Items.Count; i++)
            {
                if (clbTable.GetItemChecked(i))
                {
                    string tableName = clbTable.Items[i].ToString();
                    string classContent = GenerateClassFromTable(tableName);
                    System.IO.File.WriteAllText(System.IO.Path.Combine(lblFolderPath.Text, tableName + ".cs"), classContent);
                    AddLogs($"{tableName}.cs dosyasý oluþturuldu !");
                }
            }
            AddLogs("Ýþlem tamamlandý !");
            MessageBox.Show("Ýþlem tamamlandý !", "Baþarýlý", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private string GenerateClassFromTable(string tableName)
        {
            return "";
        }

        List<TableClass> tableList { get; set; }

        public void EditClassesObj()
        {
            AddLogs("Tablolar seçenekler doðrultusunda düzenleniyor");
            tableList.ForEach(y =>
            {
                y.Columns.ForEach(x =>
                {
                    x.ColumnName = x.TableColumnName;
                    if (cbClassFeatureFirstCharUpper.Checked)
                        x.ColumnName = char.ToUpper(x.TableColumnName[0]) + x.TableColumnName.Substring(1);

                    if (cbInterfaceActive.Checked)
                        x.InterfaceName = "I" + char.ToUpper(x.TableColumnName[0]) + x.TableColumnName.Substring(1);


                });
                if (cbClassNameFirstCharUpper.Checked)
                    y.TableName = char.ToUpper(y.OriginalTableName[0]) + y.OriginalTableName.Substring(1);
                else
                    y.TableName = y.OriginalTableName;
            });

            string interfacePath = Path.Combine(lblFolderPath.Text, "Interfaces");
            if (!Directory.Exists(interfacePath))
                Directory.CreateDirectory(interfacePath);

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (lblFolderPath.Text == "Yolsuz !")
            {
                MessageBox.Show("Yol seçilmemiþ");
                return;
            }

            if (string.IsNullOrEmpty(txtClassesNamespace.Text))
                txtClassesNamespace.Text = "DefaultNameSpace";

            converter = new CSharpConverter(options);

            var seciliOgeListesi = clbTable.CheckedItems.Cast<object>()
                                             .Select(x => x.ToString())
                                             .ToList();
            tableList = new List<TableClass>();
            seciliOgeListesi.ForEach(t =>
            {
                tableList.Add(context.GetColumnsByTableName(t));
            });

            EditClassesObj();

            int i = 0;
            tableList.ForEach(c =>
            {
                string code = converter.ConvertToCode(c);
                string filePath = Path.Combine(lblFolderPath.Text, "Classes");
                if (!Directory.Exists(filePath))
                    Directory.CreateDirectory(filePath);
                AddLogs($"{c.TableName} tablosu {filePath} konumuna oluþturuldu.");
                File.WriteAllText(Path.Combine($"{filePath}\\{c.TableName}.cs"), code);
                i++;
            });

            AddLogs($"{tableList.Count().ToString()}/{i.ToString()} oluþturuldu !");
        }




        private void rbMssql_CheckedChanged(object sender, EventArgs e)
        {
            if (rbMssql.Checked)
                txtConnectionString.Text = "Server=DESKTOP-VO47TI4; User ID=sa;Password=1234;TrustServerCertificate=True;Database=DMS_EFATURA;";
        }

        private void rbPostgresql_CheckedChanged(object sender, EventArgs e)
        {
            if (rbPostgresql.Checked)
                txtConnectionString.Text = "Host=localhost;Port=5432;Database=postgres;Username=postgres";
        }

        private void rbMysql_CheckedChanged(object sender, EventArgs e)
        {
            if (rbMysql.Checked)
                txtConnectionString.Text = "Server=localhost;Database=myDataBase;Uid=myUsername;Pwd=myPassword;";
        }

        private void rbSqlite_CheckedChanged(object sender, EventArgs e)
        {
            if (rbSqlite.Checked)
                txtConnectionString.Text = "Data Source=c:\\mydb.db;Version=3;";
        }

        private void toolStripMenuItem2_Click(object sender, EventArgs e)
        {
            new Form3().Show();
        }

        private void toolStripMenuItem1_Click(object sender, EventArgs e)
        {
            new Form2().Show();
        }
    }
}
