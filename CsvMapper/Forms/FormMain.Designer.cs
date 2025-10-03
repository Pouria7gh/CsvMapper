namespace CsvMapper.Forms
{
    partial class FormMain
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
            btnMapDelete = new Button();
            btnDeleteDatabase = new Button();
            btnChooseFile = new Button();
            btnAddMap = new Button();
            btnAddDatabase = new Button();
            label3 = new Label();
            label2 = new Label();
            labelDatabase = new Label();
            cbMap = new ComboBox();
            tbResult = new RichTextBox();
            cbDatabase = new ComboBox();
            tbFile = new TextBox();
            btnStart = new Button();
            btnEditMap = new Button();
            btnEditDatabase = new Button();
            backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            SuspendLayout();
            // 
            // btnMapDelete
            // 
            btnMapDelete.BackColor = SystemColors.Control;
            btnMapDelete.ForeColor = SystemColors.ActiveCaptionText;
            btnMapDelete.Location = new Point(851, 83);
            btnMapDelete.Name = "btnMapDelete";
            btnMapDelete.Size = new Size(112, 34);
            btnMapDelete.TabIndex = 24;
            btnMapDelete.Text = "Delete";
            btnMapDelete.UseVisualStyleBackColor = false;
            btnMapDelete.Click += btnMapDelete_Click;
            // 
            // btnDeleteDatabase
            // 
            btnDeleteDatabase.BackColor = SystemColors.Control;
            btnDeleteDatabase.ForeColor = SystemColors.ActiveCaptionText;
            btnDeleteDatabase.Location = new Point(851, 32);
            btnDeleteDatabase.Name = "btnDeleteDatabase";
            btnDeleteDatabase.Size = new Size(112, 34);
            btnDeleteDatabase.TabIndex = 23;
            btnDeleteDatabase.Text = "Delete";
            btnDeleteDatabase.UseVisualStyleBackColor = false;
            btnDeleteDatabase.Click += btnDeleteDatabase_Click;
            // 
            // btnChooseFile
            // 
            btnChooseFile.BackColor = SystemColors.Control;
            btnChooseFile.Location = new Point(851, 135);
            btnChooseFile.Name = "btnChooseFile";
            btnChooseFile.Size = new Size(112, 39);
            btnChooseFile.TabIndex = 22;
            btnChooseFile.Text = "Choose";
            btnChooseFile.UseVisualStyleBackColor = false;
            btnChooseFile.Click += btnChooseFile_Click;
            // 
            // btnAddMap
            // 
            btnAddMap.BackColor = SystemColors.Control;
            btnAddMap.Location = new Point(615, 84);
            btnAddMap.Name = "btnAddMap";
            btnAddMap.Size = new Size(112, 34);
            btnAddMap.TabIndex = 21;
            btnAddMap.Text = "Add";
            btnAddMap.UseVisualStyleBackColor = false;
            btnAddMap.Click += btnAddMap_Click;
            // 
            // btnAddDatabase
            // 
            btnAddDatabase.BackColor = SystemColors.Control;
            btnAddDatabase.Location = new Point(615, 32);
            btnAddDatabase.Name = "btnAddDatabase";
            btnAddDatabase.Size = new Size(112, 34);
            btnAddDatabase.TabIndex = 20;
            btnAddDatabase.Text = "Add";
            btnAddDatabase.UseVisualStyleBackColor = false;
            btnAddDatabase.Click += btnAddDatabase_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(12, 82);
            label3.Name = "label3";
            label3.Size = new Size(74, 32);
            label3.TabIndex = 19;
            label3.Text = "Map :";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(12, 134);
            label2.Name = "label2";
            label2.Size = new Size(63, 32);
            label2.TabIndex = 18;
            label2.Text = "File :";
            // 
            // labelDatabase
            // 
            labelDatabase.AutoSize = true;
            labelDatabase.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelDatabase.Location = new Point(12, 31);
            labelDatabase.Name = "labelDatabase";
            labelDatabase.Size = new Size(124, 32);
            labelDatabase.TabIndex = 17;
            labelDatabase.Text = "Database :";
            // 
            // cbMap
            // 
            cbMap.DropDownStyle = ComboBoxStyle.DropDownList;
            cbMap.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cbMap.FormattingEnabled = true;
            cbMap.Location = new Point(142, 83);
            cbMap.Name = "cbMap";
            cbMap.Size = new Size(467, 40);
            cbMap.TabIndex = 15;
            // 
            // tbResult
            // 
            tbResult.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            tbResult.BorderStyle = BorderStyle.FixedSingle;
            tbResult.Location = new Point(12, 217);
            tbResult.Name = "tbResult";
            tbResult.ReadOnly = true;
            tbResult.Size = new Size(953, 209);
            tbResult.TabIndex = 14;
            tbResult.Text = "";
            // 
            // cbDatabase
            // 
            cbDatabase.DropDownStyle = ComboBoxStyle.DropDownList;
            cbDatabase.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cbDatabase.FormattingEnabled = true;
            cbDatabase.Location = new Point(142, 31);
            cbDatabase.Name = "cbDatabase";
            cbDatabase.Size = new Size(467, 40);
            cbDatabase.TabIndex = 13;
            // 
            // tbFile
            // 
            tbFile.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            tbFile.Location = new Point(142, 135);
            tbFile.Name = "tbFile";
            tbFile.ReadOnly = true;
            tbFile.Size = new Size(703, 39);
            tbFile.TabIndex = 26;
            // 
            // btnStart
            // 
            btnStart.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnStart.BackColor = SystemColors.Control;
            btnStart.ForeColor = SystemColors.ControlText;
            btnStart.Location = new Point(853, 432);
            btnStart.Name = "btnStart";
            btnStart.Size = new Size(112, 34);
            btnStart.TabIndex = 27;
            btnStart.Text = "Start";
            btnStart.UseVisualStyleBackColor = false;
            btnStart.Click += btnStart_Click;
            // 
            // btnEditMap
            // 
            btnEditMap.BackColor = SystemColors.Control;
            btnEditMap.ForeColor = SystemColors.ActiveCaptionText;
            btnEditMap.Location = new Point(733, 84);
            btnEditMap.Name = "btnEditMap";
            btnEditMap.Size = new Size(112, 34);
            btnEditMap.TabIndex = 28;
            btnEditMap.Text = "Edit";
            btnEditMap.UseVisualStyleBackColor = false;
            btnEditMap.Click += btnEditMap_Click;
            // 
            // btnEditDatabase
            // 
            btnEditDatabase.BackColor = SystemColors.Control;
            btnEditDatabase.ForeColor = SystemColors.ActiveCaptionText;
            btnEditDatabase.Location = new Point(733, 32);
            btnEditDatabase.Name = "btnEditDatabase";
            btnEditDatabase.Size = new Size(112, 34);
            btnEditDatabase.TabIndex = 29;
            btnEditDatabase.Text = "Edit";
            btnEditDatabase.UseVisualStyleBackColor = false;
            btnEditDatabase.Click += btnEditDatabase_Click;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(977, 478);
            Controls.Add(btnEditDatabase);
            Controls.Add(btnEditMap);
            Controls.Add(btnStart);
            Controls.Add(tbFile);
            Controls.Add(btnMapDelete);
            Controls.Add(btnDeleteDatabase);
            Controls.Add(btnChooseFile);
            Controls.Add(btnAddMap);
            Controls.Add(btnAddDatabase);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(labelDatabase);
            Controls.Add(cbMap);
            Controls.Add(tbResult);
            Controls.Add(cbDatabase);
            MinimumSize = new Size(999, 534);
            Name = "FormMain";
            Text = "FormMain";
            Load += FormMain_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button btnMapDelete;
        private Button btnDeleteDatabase;
        private Button btnChooseFile;
        private Button btnAddMap;
        private Button btnAddDatabase;
        private Label label3;
        private Label label2;
        private Label labelDatabase;
        private ComboBox cbMap;
        private RichTextBox tbResult;
        private ComboBox cbDatabase;
        private TextBox tbFile;
        private Button btnStart;
        private Button btnEditMap;
        private Button btnEditDatabase;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
    }
}