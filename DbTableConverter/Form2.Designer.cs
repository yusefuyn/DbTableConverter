namespace DbTableConverter
{
    partial class Form2
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            txtConnectionString = new TextBox();
            button1 = new Button();
            label2 = new Label();
            clbTable = new ComboBox();
            button2 = new Button();
            richTextBox1 = new RichTextBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(122, 23);
            label1.TabIndex = 0;
            label1.Text = "SqlCommand :";
            label1.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txtConnectionString
            // 
            txtConnectionString.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtConnectionString.Location = new Point(140, 10);
            txtConnectionString.Name = "txtConnectionString";
            txtConnectionString.Size = new Size(665, 23);
            txtConnectionString.TabIndex = 1;
            // 
            // button1
            // 
            button1.Location = new Point(811, 10);
            button1.Name = "button1";
            button1.Size = new Size(84, 23);
            button1.TabIndex = 2;
            button1.Text = "Bağlan";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // label2
            // 
            label2.Location = new Point(12, 43);
            label2.Name = "label2";
            label2.Size = new Size(122, 23);
            label2.TabIndex = 3;
            label2.Text = "Tablolar :";
            label2.TextAlign = ContentAlignment.MiddleRight;
            // 
            // clbTable
            // 
            clbTable.FormattingEnabled = true;
            clbTable.Location = new Point(140, 44);
            clbTable.Name = "clbTable";
            clbTable.Size = new Size(210, 23);
            clbTable.TabIndex = 4;
            // 
            // button2
            // 
            button2.Location = new Point(356, 44);
            button2.Name = "button2";
            button2.Size = new Size(84, 23);
            button2.TabIndex = 5;
            button2.Text = "Çek";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // richTextBox1
            // 
            richTextBox1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            richTextBox1.Location = new Point(140, 73);
            richTextBox1.Name = "richTextBox1";
            richTextBox1.Size = new Size(755, 678);
            richTextBox1.TabIndex = 6;
            richTextBox1.Text = "";
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(907, 763);
            Controls.Add(richTextBox1);
            Controls.Add(button2);
            Controls.Add(clbTable);
            Controls.Add(label2);
            Controls.Add(button1);
            Controls.Add(txtConnectionString);
            Controls.Add(label1);
            Name = "Form2";
            Text = "Sql Table To Ag Grid Columns";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtConnectionString;
        private Button button1;
        private Label label2;
        private ComboBox clbTable;
        private Button button2;
        private RichTextBox richTextBox1;
    }
}