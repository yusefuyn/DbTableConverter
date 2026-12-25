namespace DbTableConverter
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            txtConnectionString = new TextBox();
            label1 = new Label();
            btnConnect = new Button();
            rtbLogs = new RichTextBox();
            label2 = new Label();
            clbTable = new CheckedListBox();
            label3 = new Label();
            panel1 = new Panel();
            rbSqlite = new RadioButton();
            rbMysql = new RadioButton();
            rbPostgresql = new RadioButton();
            rbMssql = new RadioButton();
            label4 = new Label();
            btnAllSelectOrUnSelect = new Button();
            panel2 = new Panel();
            rbCSharp = new RadioButton();
            label5 = new Label();
            panel3 = new Panel();
            rbSplitFile = new RadioButton();
            rbOneFile = new RadioButton();
            label6 = new Label();
            panel4 = new Panel();
            btnFolderSelect = new Button();
            lblFolderPath = new Label();
            label7 = new Label();
            btnSave = new Button();
            cbInterfaceActive = new CheckBox();
            cbMaxMinActive = new CheckBox();
            cbAllFeatureNullable = new CheckBox();
            cbMaxMinMessageActive = new CheckBox();
            cbClassNameFirstCharUpper = new CheckBox();
            cbClassFeatureFirstCharUpper = new CheckBox();
            txtInterfaceNamespace = new TextBox();
            label8 = new Label();
            label9 = new Label();
            txtClassesNamespace = new TextBox();
            label10 = new Label();
            tbClassAttributes = new TextBox();
            Label11 = new Label();
            tbPropertyAttributes = new TextBox();
            label12 = new Label();
            tbUsings = new TextBox();
            contextMenuStrip1 = new ContextMenuStrip(components);
            toolStripMenuItem1 = new ToolStripMenuItem();
            toolStripMenuItem2 = new ToolStripMenuItem();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            panel3.SuspendLayout();
            panel4.SuspendLayout();
            contextMenuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // txtConnectionString
            // 
            txtConnectionString.Location = new Point(146, 48);
            txtConnectionString.Name = "txtConnectionString";
            txtConnectionString.Size = new Size(961, 23);
            txtConnectionString.TabIndex = 0;
            txtConnectionString.Text = "Server=DESKTOP-VO47TI4; User ID=sa;Password=1234;TrustServerCertificate=True;Database=DMS_EFATURA;";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(39, 51);
            label1.Name = "label1";
            label1.Size = new Size(102, 15);
            label1.TabIndex = 1;
            label1.Text = "Bağlantı Cümlesi :";
            // 
            // btnConnect
            // 
            btnConnect.Location = new Point(445, 613);
            btnConnect.Name = "btnConnect";
            btnConnect.Size = new Size(659, 23);
            btnConnect.TabIndex = 2;
            btnConnect.Text = "Bağlan";
            btnConnect.UseVisualStyleBackColor = true;
            btnConnect.Click += button1_Click;
            // 
            // rtbLogs
            // 
            rtbLogs.Location = new Point(146, 671);
            rtbLogs.Name = "rtbLogs";
            rtbLogs.Size = new Size(961, 96);
            rtbLogs.TabIndex = 3;
            rtbLogs.Text = "";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(95, 674);
            label2.Name = "label2";
            label2.Size = new Size(46, 15);
            label2.TabIndex = 4;
            label2.Text = "Loglar :";
            // 
            // clbTable
            // 
            clbTable.FormattingEnabled = true;
            clbTable.Location = new Point(146, 103);
            clbTable.Name = "clbTable";
            clbTable.Size = new Size(293, 562);
            clbTable.TabIndex = 5;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(87, 105);
            label3.Name = "label3";
            label3.Size = new Size(55, 15);
            label3.TabIndex = 6;
            label3.Text = "Tablolar :";
            // 
            // panel1
            // 
            panel1.Controls.Add(rbSqlite);
            panel1.Controls.Add(rbMysql);
            panel1.Controls.Add(rbPostgresql);
            panel1.Controls.Add(rbMssql);
            panel1.Controls.Add(label4);
            panel1.Location = new Point(12, 12);
            panel1.Name = "panel1";
            panel1.Size = new Size(1095, 30);
            panel1.TabIndex = 7;
            // 
            // rbSqlite
            // 
            rbSqlite.AutoSize = true;
            rbSqlite.Location = new Point(364, 5);
            rbSqlite.Name = "rbSqlite";
            rbSqlite.Size = new Size(54, 19);
            rbSqlite.TabIndex = 11;
            rbSqlite.TabStop = true;
            rbSqlite.Text = "Sqlite";
            rbSqlite.UseVisualStyleBackColor = true;
            rbSqlite.CheckedChanged += rbSqlite_CheckedChanged;
            // 
            // rbMysql
            // 
            rbMysql.AutoSize = true;
            rbMysql.Location = new Point(295, 5);
            rbMysql.Name = "rbMysql";
            rbMysql.Size = new Size(63, 19);
            rbMysql.TabIndex = 10;
            rbMysql.TabStop = true;
            rbMysql.Text = "MySQL";
            rbMysql.UseVisualStyleBackColor = true;
            rbMysql.CheckedChanged += rbMysql_CheckedChanged;
            // 
            // rbPostgresql
            // 
            rbPostgresql.AutoSize = true;
            rbPostgresql.Location = new Point(203, 5);
            rbPostgresql.Name = "rbPostgresql";
            rbPostgresql.Size = new Size(86, 19);
            rbPostgresql.TabIndex = 9;
            rbPostgresql.TabStop = true;
            rbPostgresql.Text = "PostgreSQL";
            rbPostgresql.UseVisualStyleBackColor = true;
            rbPostgresql.CheckedChanged += rbPostgresql_CheckedChanged;
            // 
            // rbMssql
            // 
            rbMssql.AutoSize = true;
            rbMssql.Checked = true;
            rbMssql.Location = new Point(134, 5);
            rbMssql.Name = "rbMssql";
            rbMssql.Size = new Size(62, 19);
            rbMssql.TabIndex = 8;
            rbMssql.TabStop = true;
            rbMssql.Text = "MsSQL";
            rbMssql.UseVisualStyleBackColor = true;
            rbMssql.CheckedChanged += rbMssql_CheckedChanged;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(40, 7);
            label4.Name = "label4";
            label4.Size = new Size(88, 15);
            label4.TabIndex = 8;
            label4.Text = "Veri tabanı tipi :";
            // 
            // btnAllSelectOrUnSelect
            // 
            btnAllSelectOrUnSelect.Location = new Point(146, 76);
            btnAllSelectOrUnSelect.Name = "btnAllSelectOrUnSelect";
            btnAllSelectOrUnSelect.Size = new Size(293, 23);
            btnAllSelectOrUnSelect.TabIndex = 8;
            btnAllSelectOrUnSelect.Text = "Tümünü Seç";
            btnAllSelectOrUnSelect.UseVisualStyleBackColor = true;
            btnAllSelectOrUnSelect.Click += button2_Click;
            // 
            // panel2
            // 
            panel2.Controls.Add(rbCSharp);
            panel2.Controls.Add(label5);
            panel2.Location = new Point(445, 77);
            panel2.Name = "panel2";
            panel2.Size = new Size(662, 29);
            panel2.TabIndex = 9;
            // 
            // rbCSharp
            // 
            rbCSharp.AutoSize = true;
            rbCSharp.Checked = true;
            rbCSharp.Location = new Point(97, 5);
            rbCSharp.Name = "rbCSharp";
            rbCSharp.Size = new Size(40, 19);
            rbCSharp.TabIndex = 10;
            rbCSharp.TabStop = true;
            rbCSharp.Text = "C#";
            rbCSharp.UseVisualStyleBackColor = true;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(61, 7);
            label5.Name = "label5";
            label5.Size = new Size(30, 15);
            label5.TabIndex = 10;
            label5.Text = "Dil : ";
            // 
            // panel3
            // 
            panel3.Controls.Add(rbSplitFile);
            panel3.Controls.Add(rbOneFile);
            panel3.Controls.Add(label6);
            panel3.Location = new Point(445, 109);
            panel3.Name = "panel3";
            panel3.Size = new Size(662, 29);
            panel3.TabIndex = 11;
            // 
            // rbSplitFile
            // 
            rbSplitFile.AutoSize = true;
            rbSplitFile.Checked = true;
            rbSplitFile.Location = new Point(196, 5);
            rbSplitFile.Name = "rbSplitFile";
            rbSplitFile.Size = new Size(125, 19);
            rbSplitFile.TabIndex = 11;
            rbSplitFile.TabStop = true;
            rbSplitFile.Text = "Her tablo bir dosya";
            rbSplitFile.UseVisualStyleBackColor = true;
            // 
            // rbOneFile
            // 
            rbOneFile.AutoSize = true;
            rbOneFile.Enabled = false;
            rbOneFile.Location = new Point(97, 5);
            rbOneFile.Name = "rbOneFile";
            rbOneFile.Size = new Size(94, 19);
            rbOneFile.TabIndex = 10;
            rbOneFile.Text = "Tek bir dosya";
            rbOneFile.UseVisualStyleBackColor = true;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(3, 7);
            label6.Name = "label6";
            label6.Size = new Size(88, 15);
            label6.TabIndex = 10;
            label6.Text = "Çıkartma Şekli :";
            // 
            // panel4
            // 
            panel4.Controls.Add(btnFolderSelect);
            panel4.Controls.Add(lblFolderPath);
            panel4.Controls.Add(label7);
            panel4.Location = new Point(445, 139);
            panel4.Name = "panel4";
            panel4.Size = new Size(662, 29);
            panel4.TabIndex = 12;
            // 
            // btnFolderSelect
            // 
            btnFolderSelect.Location = new Point(584, 3);
            btnFolderSelect.Name = "btnFolderSelect";
            btnFolderSelect.Size = new Size(75, 23);
            btnFolderSelect.TabIndex = 13;
            btnFolderSelect.Text = "Yollu Ol !";
            btnFolderSelect.UseVisualStyleBackColor = true;
            btnFolderSelect.Click += button3_Click;
            // 
            // lblFolderPath
            // 
            lblFolderPath.AutoSize = true;
            lblFolderPath.Location = new Point(93, 7);
            lblFolderPath.Name = "lblFolderPath";
            lblFolderPath.Size = new Size(46, 15);
            lblFolderPath.TabIndex = 13;
            lblFolderPath.Text = "Yolsuz !";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(46, 7);
            label7.Name = "label7";
            label7.Size = new Size(45, 15);
            label7.TabIndex = 10;
            label7.Text = "Klasör :";
            // 
            // btnSave
            // 
            btnSave.Location = new Point(445, 642);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(659, 23);
            btnSave.TabIndex = 13;
            btnSave.Text = "Çıkar GÖSTER !";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // cbInterfaceActive
            // 
            cbInterfaceActive.AutoSize = true;
            cbInterfaceActive.Checked = true;
            cbInterfaceActive.CheckState = CheckState.Checked;
            cbInterfaceActive.Location = new Point(445, 174);
            cbInterfaceActive.Name = "cbInterfaceActive";
            cbInterfaceActive.Size = new Size(199, 19);
            cbInterfaceActive.TabIndex = 14;
            cbInterfaceActive.Text = "Aynı Özellikleri Interface'de topla";
            cbInterfaceActive.UseVisualStyleBackColor = true;
            // 
            // cbMaxMinActive
            // 
            cbMaxMinActive.AutoSize = true;
            cbMaxMinActive.Checked = true;
            cbMaxMinActive.CheckState = CheckState.Checked;
            cbMaxMinActive.Location = new Point(445, 194);
            cbMaxMinActive.Name = "cbMaxMinActive";
            cbMaxMinActive.Size = new Size(183, 19);
            cbMaxMinActive.TabIndex = 15;
            cbMaxMinActive.Text = "Max min olayınıda kontrol et !";
            cbMaxMinActive.UseVisualStyleBackColor = true;
            // 
            // cbAllFeatureNullable
            // 
            cbAllFeatureNullable.AutoSize = true;
            cbAllFeatureNullable.Location = new Point(445, 215);
            cbAllFeatureNullable.Name = "cbAllFeatureNullable";
            cbAllFeatureNullable.Size = new Size(174, 19);
            cbAllFeatureNullable.TabIndex = 16;
            cbAllFeatureNullable.Text = "Hepsini null olabilir işaretle !";
            cbAllFeatureNullable.UseVisualStyleBackColor = true;
            // 
            // cbMaxMinMessageActive
            // 
            cbMaxMinMessageActive.AutoSize = true;
            cbMaxMinMessageActive.Checked = true;
            cbMaxMinMessageActive.CheckState = CheckState.Checked;
            cbMaxMinMessageActive.Location = new Point(664, 174);
            cbMaxMinMessageActive.Name = "cbMaxMinMessageActive";
            cbMaxMinMessageActive.Size = new Size(172, 19);
            cbMaxMinMessageActive.TabIndex = 17;
            cbMaxMinMessageActive.Text = "Max Min Mesajlarını yazdır !";
            cbMaxMinMessageActive.UseVisualStyleBackColor = true;
            // 
            // cbClassNameFirstCharUpper
            // 
            cbClassNameFirstCharUpper.AutoSize = true;
            cbClassNameFirstCharUpper.Checked = true;
            cbClassNameFirstCharUpper.CheckState = CheckState.Checked;
            cbClassNameFirstCharUpper.Location = new Point(664, 215);
            cbClassNameFirstCharUpper.Name = "cbClassNameFirstCharUpper";
            cbClassNameFirstCharUpper.Size = new Size(332, 19);
            cbClassNameFirstCharUpper.TabIndex = 18;
            cbClassNameFirstCharUpper.Text = "Sınıf baş harflerini büyült (Attribute ile orjinal isim geçilir !)";
            cbClassNameFirstCharUpper.UseVisualStyleBackColor = true;
            // 
            // cbClassFeatureFirstCharUpper
            // 
            cbClassFeatureFirstCharUpper.AutoSize = true;
            cbClassFeatureFirstCharUpper.Checked = true;
            cbClassFeatureFirstCharUpper.CheckState = CheckState.Checked;
            cbClassFeatureFirstCharUpper.Location = new Point(664, 194);
            cbClassFeatureFirstCharUpper.Name = "cbClassFeatureFirstCharUpper";
            cbClassFeatureFirstCharUpper.Size = new Size(370, 19);
            cbClassFeatureFirstCharUpper.TabIndex = 19;
            cbClassFeatureFirstCharUpper.Text = "Sınıf Özellik baş harflerini büyült (Attribute ile orjinal isim geçilir !)";
            cbClassFeatureFirstCharUpper.UseVisualStyleBackColor = true;
            // 
            // txtInterfaceNamespace
            // 
            txtInterfaceNamespace.Location = new Point(572, 269);
            txtInterfaceNamespace.Name = "txtInterfaceNamespace";
            txtInterfaceNamespace.Size = new Size(532, 23);
            txtInterfaceNamespace.TabIndex = 20;
            txtInterfaceNamespace.Text = "DefaultNamespace";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(463, 272);
            label8.Name = "label8";
            label8.Size = new Size(102, 15);
            label8.TabIndex = 21;
            label8.Text = "Arayüz İsimUzayı :";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(476, 301);
            label9.Name = "label9";
            label9.Size = new Size(89, 15);
            label9.TabIndex = 23;
            label9.Text = "Sınıf İsimUzayı :";
            // 
            // txtClassesNamespace
            // 
            txtClassesNamespace.Location = new Point(572, 298);
            txtClassesNamespace.Name = "txtClassesNamespace";
            txtClassesNamespace.Size = new Size(532, 23);
            txtClassesNamespace.TabIndex = 22;
            txtClassesNamespace.Text = "DefaultNamespace";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(474, 330);
            label10.Name = "label10";
            label10.Size = new Size(91, 15);
            label10.TabIndex = 25;
            label10.Text = "Sınıf Attributes :";
            // 
            // tbClassAttributes
            // 
            tbClassAttributes.Location = new Point(572, 327);
            tbClassAttributes.Name = "tbClassAttributes";
            tbClassAttributes.Size = new Size(532, 23);
            tbClassAttributes.TabIndex = 24;
            // 
            // Label11
            // 
            Label11.AutoSize = true;
            Label11.Location = new Point(462, 359);
            Label11.Name = "Label11";
            Label11.Size = new Size(103, 15);
            Label11.TabIndex = 27;
            Label11.Text = "Özellik Attributes :";
            // 
            // tbPropertyAttributes
            // 
            tbPropertyAttributes.Location = new Point(572, 356);
            tbPropertyAttributes.Name = "tbPropertyAttributes";
            tbPropertyAttributes.Size = new Size(532, 23);
            tbPropertyAttributes.TabIndex = 26;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(468, 243);
            label12.Name = "label12";
            label12.Size = new Size(97, 15);
            label12.TabIndex = 29;
            label12.Text = "Using Yönergesi :";
            // 
            // tbUsings
            // 
            tbUsings.Location = new Point(572, 240);
            tbUsings.Name = "tbUsings";
            tbUsings.Size = new Size(532, 23);
            tbUsings.TabIndex = 28;
            // 
            // contextMenuStrip1
            // 
            contextMenuStrip1.Items.AddRange(new ToolStripItem[] { toolStripMenuItem1, toolStripMenuItem2 });
            contextMenuStrip1.Name = "contextMenuStrip1";
            contextMenuStrip1.Size = new Size(150, 48);
            // 
            // toolStripMenuItem1
            // 
            toolStripMenuItem1.Name = "toolStripMenuItem1";
            toolStripMenuItem1.Size = new Size(149, 22);
            toolStripMenuItem1.Text = "Sql To Ag Grid";
            toolStripMenuItem1.Click += toolStripMenuItem1_Click;
            // 
            // toolStripMenuItem2
            // 
            toolStripMenuItem2.Name = "toolStripMenuItem2";
            toolStripMenuItem2.Size = new Size(149, 22);
            toolStripMenuItem2.Text = "C# To Ag Grid";
            toolStripMenuItem2.Click += toolStripMenuItem2_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1119, 775);
            ContextMenuStrip = contextMenuStrip1;
            Controls.Add(label12);
            Controls.Add(tbUsings);
            Controls.Add(Label11);
            Controls.Add(tbPropertyAttributes);
            Controls.Add(label10);
            Controls.Add(tbClassAttributes);
            Controls.Add(label9);
            Controls.Add(txtClassesNamespace);
            Controls.Add(label8);
            Controls.Add(txtInterfaceNamespace);
            Controls.Add(cbClassFeatureFirstCharUpper);
            Controls.Add(cbClassNameFirstCharUpper);
            Controls.Add(cbMaxMinMessageActive);
            Controls.Add(cbAllFeatureNullable);
            Controls.Add(cbMaxMinActive);
            Controls.Add(cbInterfaceActive);
            Controls.Add(btnSave);
            Controls.Add(panel4);
            Controls.Add(panel3);
            Controls.Add(panel2);
            Controls.Add(btnAllSelectOrUnSelect);
            Controls.Add(panel1);
            Controls.Add(label3);
            Controls.Add(clbTable);
            Controls.Add(label2);
            Controls.Add(rtbLogs);
            Controls.Add(btnConnect);
            Controls.Add(label1);
            Controls.Add(txtConnectionString);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form1";
            Text = "[Yussefuynstein] DB Table To Class";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            contextMenuStrip1.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtConnectionString;
        private Label label1;
        private Button btnConnect;
        private RichTextBox rtbLogs;
        private Label label2;
        private CheckedListBox clbTable;
        private Label label3;
        private Panel panel1;
        private Label label4;
        private RadioButton rbMssql;
        private Button btnAllSelectOrUnSelect;
        private Panel panel2;
        private RadioButton rbCSharp;
        private Label label5;
        private Panel panel3;
        private RadioButton rbSplitFile;
        private RadioButton rbOneFile;
        private Label label6;
        private Panel panel4;
        private Button btnFolderSelect;
        private Label lblFolderPath;
        private Label label7;
        private Button btnSave;
        private CheckBox cbInterfaceActive;
        private CheckBox cbMaxMinActive;
        private CheckBox cbAllFeatureNullable;
        private CheckBox cbMaxMinMessageActive;
        private CheckBox cbClassNameFirstCharUpper;
        private CheckBox cbClassFeatureFirstCharUpper;
        private TextBox txtInterfaceNamespace;
        private Label label8;
        private Label label9;
        private TextBox txtClassesNamespace;
        private Label label10;
        private TextBox tbClassAttributes;
        private Label Label11;
        private TextBox tbPropertyAttributes;
        private Label label12;
        private TextBox tbUsings;
        private RadioButton rbPostgresql;
        private RadioButton rbMysql;
        private RadioButton rbSqlite;
        private ContextMenuStrip contextMenuStrip1;
        private ToolStripMenuItem toolStripMenuItem1;
        private ToolStripMenuItem toolStripMenuItem2;
    }
}
