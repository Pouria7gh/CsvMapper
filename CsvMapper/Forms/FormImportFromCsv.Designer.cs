namespace CsvMapper.Forms
{
    partial class FormImportFromCsv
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
            btnChooseFile = new Button();
            tbCsvPath = new TextBox();
            cbOverrideRows = new CheckBox();
            cbAvoidDuplication = new CheckBox();
            cbUseDefaultValues = new CheckBox();
            btnImport = new Button();
            SuspendLayout();
            // 
            // btnChooseFile
            // 
            btnChooseFile.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnChooseFile.Location = new Point(564, 37);
            btnChooseFile.Name = "btnChooseFile";
            btnChooseFile.Size = new Size(112, 39);
            btnChooseFile.TabIndex = 0;
            btnChooseFile.Text = "Choose";
            btnChooseFile.UseVisualStyleBackColor = true;
            btnChooseFile.Click += btnChooseFile_Click;
            // 
            // tbCsvPath
            // 
            tbCsvPath.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            tbCsvPath.Location = new Point(12, 37);
            tbCsvPath.Name = "tbCsvPath";
            tbCsvPath.ReadOnly = true;
            tbCsvPath.Size = new Size(546, 39);
            tbCsvPath.TabIndex = 1;
            // 
            // cbOverrideRows
            // 
            cbOverrideRows.AutoSize = true;
            cbOverrideRows.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cbOverrideRows.Location = new Point(12, 101);
            cbOverrideRows.Name = "cbOverrideRows";
            cbOverrideRows.Size = new Size(177, 34);
            cbOverrideRows.TabIndex = 2;
            cbOverrideRows.Text = "Override rows";
            cbOverrideRows.UseVisualStyleBackColor = true;
            cbOverrideRows.CheckedChanged += cbOverrideRows_CheckedChanged;
            // 
            // cbAvoidDuplication
            // 
            cbAvoidDuplication.AutoSize = true;
            cbAvoidDuplication.Checked = true;
            cbAvoidDuplication.CheckState = CheckState.Checked;
            cbAvoidDuplication.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cbAvoidDuplication.Location = new Point(12, 136);
            cbAvoidDuplication.Name = "cbAvoidDuplication";
            cbAvoidDuplication.Size = new Size(312, 34);
            cbAvoidDuplication.TabIndex = 3;
            cbAvoidDuplication.Text = "Do not import existing fields";
            cbAvoidDuplication.UseVisualStyleBackColor = true;
            // 
            // cbUseDefaultValues
            // 
            cbUseDefaultValues.AutoSize = true;
            cbUseDefaultValues.Checked = true;
            cbUseDefaultValues.CheckState = CheckState.Checked;
            cbUseDefaultValues.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cbUseDefaultValues.Location = new Point(12, 171);
            cbUseDefaultValues.Name = "cbUseDefaultValues";
            cbUseDefaultValues.Size = new Size(326, 34);
            cbUseDefaultValues.TabIndex = 4;
            cbUseDefaultValues.Text = "Use default destination values";
            cbUseDefaultValues.UseVisualStyleBackColor = true;
            // 
            // btnImport
            // 
            btnImport.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnImport.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnImport.Location = new Point(564, 183);
            btnImport.Name = "btnImport";
            btnImport.Size = new Size(112, 42);
            btnImport.TabIndex = 5;
            btnImport.Text = "Import";
            btnImport.UseVisualStyleBackColor = true;
            btnImport.Click += btnImport_Click;
            // 
            // FormImportFromCsv
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(688, 237);
            Controls.Add(btnImport);
            Controls.Add(cbUseDefaultValues);
            Controls.Add(cbAvoidDuplication);
            Controls.Add(cbOverrideRows);
            Controls.Add(tbCsvPath);
            Controls.Add(btnChooseFile);
            MaximizeBox = false;
            MaximumSize = new Size(710, 293);
            MinimumSize = new Size(710, 293);
            Name = "FormImportFromCsv";
            Text = "File Options";
            Load += FormImportFromCsv_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnChooseFile;
        private Button btnImport;
        internal TextBox tbCsvPath;
        internal CheckBox cbOverrideRows;
        internal CheckBox cbAvoidDuplication;
        internal CheckBox cbUseDefaultValues;
    }
}