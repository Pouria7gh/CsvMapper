namespace CsvMapper.Forms
{
    partial class FormAddEditDb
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
            label2 = new Label();
            btnAddEdit = new Button();
            tbDbName = new TextBox();
            tbConnectionString = new TextBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(12, 18);
            label1.Name = "label1";
            label1.Size = new Size(173, 30);
            label1.TabIndex = 0;
            label1.Text = "Database name :";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(12, 115);
            label2.Name = "label2";
            label2.Size = new Size(194, 30);
            label2.TabIndex = 1;
            label2.Text = "Connection string :";
            // 
            // btnAddEdit
            // 
            btnAddEdit.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnAddEdit.Location = new Point(601, 217);
            btnAddEdit.Name = "btnAddEdit";
            btnAddEdit.Size = new Size(112, 41);
            btnAddEdit.TabIndex = 2;
            btnAddEdit.Text = "button1";
            btnAddEdit.UseVisualStyleBackColor = true;
            btnAddEdit.Click += btnAddEdit_Click;
            // 
            // tbDbName
            // 
            tbDbName.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            tbDbName.Location = new Point(12, 51);
            tbDbName.Name = "tbDbName";
            tbDbName.Size = new Size(701, 37);
            tbDbName.TabIndex = 3;
            // 
            // tbConnectionString
            // 
            tbConnectionString.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            tbConnectionString.Location = new Point(12, 148);
            tbConnectionString.Name = "tbConnectionString";
            tbConnectionString.Size = new Size(701, 37);
            tbConnectionString.TabIndex = 4;
            // 
            // FormAddEditDb
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(729, 270);
            Controls.Add(tbConnectionString);
            Controls.Add(tbDbName);
            Controls.Add(btnAddEdit);
            Controls.Add(label2);
            Controls.Add(label1);
            MaximizeBox = false;
            Name = "FormAddEditDb";
            Text = "FormAddEditDb";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        public Button btnAddEdit;
        public TextBox tbDbName;
        public TextBox tbConnectionString;
    }
}