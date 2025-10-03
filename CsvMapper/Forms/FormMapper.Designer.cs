namespace CsvMapper.Forms
{
    partial class FormMapper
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormMapper));
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            toolStrip1 = new ToolStrip();
            btnSaveMap = new ToolStripButton();
            btnSaveAsMap = new ToolStripButton();
            btnCsvImport = new ToolStripButton();
            btnClearRows = new ToolStripButton();
            btnDeleteMap = new ToolStripButton();
            dgvMap = new DataGridView();
            labelStatus = new Label();
            label2 = new Label();
            tbMapName = new TextBox();
            toolStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMap).BeginInit();
            SuspendLayout();
            // 
            // toolStrip1
            // 
            toolStrip1.BackColor = Color.White;
            toolStrip1.ImageScalingSize = new Size(24, 24);
            toolStrip1.Items.AddRange(new ToolStripItem[] { btnSaveMap, btnSaveAsMap, btnCsvImport, btnClearRows, btnDeleteMap });
            toolStrip1.Location = new Point(0, 0);
            toolStrip1.Name = "toolStrip1";
            toolStrip1.Size = new Size(1066, 37);
            toolStrip1.TabIndex = 0;
            toolStrip1.Text = "toolStrip1";
            // 
            // btnSaveMap
            // 
            btnSaveMap.DisplayStyle = ToolStripItemDisplayStyle.Text;
            btnSaveMap.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnSaveMap.Image = (Image)resources.GetObject("btnSaveMap.Image");
            btnSaveMap.ImageTransparentColor = Color.Magenta;
            btnSaveMap.Name = "btnSaveMap";
            btnSaveMap.Size = new Size(57, 32);
            btnSaveMap.Text = "Save";
            btnSaveMap.Click += btnSaveMap_Click;
            // 
            // btnSaveAsMap
            // 
            btnSaveAsMap.DisplayStyle = ToolStripItemDisplayStyle.Text;
            btnSaveAsMap.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnSaveAsMap.Image = (Image)resources.GetObject("btnSaveAsMap.Image");
            btnSaveAsMap.ImageTransparentColor = Color.Magenta;
            btnSaveAsMap.Name = "btnSaveAsMap";
            btnSaveAsMap.Size = new Size(80, 32);
            btnSaveAsMap.Text = "Sava as";
            btnSaveAsMap.Click += btnSaveAsMap_Click;
            // 
            // btnCsvImport
            // 
            btnCsvImport.DisplayStyle = ToolStripItemDisplayStyle.Text;
            btnCsvImport.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnCsvImport.Image = (Image)resources.GetObject("btnCsvImport.Image");
            btnCsvImport.ImageTransparentColor = Color.Magenta;
            btnCsvImport.Name = "btnCsvImport";
            btnCsvImport.Size = new Size(155, 32);
            btnCsvImport.Text = "Import from csv";
            btnCsvImport.Click += btnCsvImport_Click;
            // 
            // btnClearRows
            // 
            btnClearRows.DisplayStyle = ToolStripItemDisplayStyle.Text;
            btnClearRows.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnClearRows.Image = (Image)resources.GetObject("btnClearRows.Image");
            btnClearRows.ImageTransparentColor = Color.Magenta;
            btnClearRows.Name = "btnClearRows";
            btnClearRows.Size = new Size(106, 32);
            btnClearRows.Text = "Clear rows";
            btnClearRows.Click += btnClearRows_Click;
            // 
            // btnDeleteMap
            // 
            btnDeleteMap.DisplayStyle = ToolStripItemDisplayStyle.Text;
            btnDeleteMap.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnDeleteMap.Image = (Image)resources.GetObject("btnDeleteMap.Image");
            btnDeleteMap.ImageTransparentColor = Color.Magenta;
            btnDeleteMap.Name = "btnDeleteMap";
            btnDeleteMap.Size = new Size(116, 32);
            btnDeleteMap.Text = "Delete map";
            btnDeleteMap.Click += btnDeleteMap_Click;
            // 
            // dgvMap
            // 
            dgvMap.AllowUserToDeleteRows = false;
            dgvMap.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvMap.BackgroundColor = Color.White;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = SystemColors.Control;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle1.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvMap.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvMap.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = SystemColors.Window;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 11F);
            dataGridViewCellStyle2.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvMap.DefaultCellStyle = dataGridViewCellStyle2;
            dgvMap.Location = new Point(12, 40);
            dgvMap.Name = "dgvMap";
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = SystemColors.Control;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle3.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.True;
            dgvMap.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            dgvMap.RowHeadersWidth = 62;
            dgvMap.Size = new Size(1042, 542);
            dgvMap.TabIndex = 1;
            dgvMap.KeyDown += dgvMap_KeyDown;
            // 
            // labelStatus
            // 
            labelStatus.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            labelStatus.AutoSize = true;
            labelStatus.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelStatus.Location = new Point(12, 591);
            labelStatus.Name = "labelStatus";
            labelStatus.Size = new Size(62, 28);
            labelStatus.TabIndex = 2;
            labelStatus.Text = "saved";
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(723, 591);
            label2.Name = "label2";
            label2.Size = new Size(122, 30);
            label2.TabIndex = 5;
            label2.Text = "Map name:";
            // 
            // tbMapName
            // 
            tbMapName.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            tbMapName.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            tbMapName.Location = new Point(851, 589);
            tbMapName.Name = "tbMapName";
            tbMapName.Size = new Size(203, 34);
            tbMapName.TabIndex = 6;
            // 
            // FormMapper
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1066, 634);
            Controls.Add(tbMapName);
            Controls.Add(label2);
            Controls.Add(labelStatus);
            Controls.Add(dgvMap);
            Controls.Add(toolStrip1);
            MinimumSize = new Size(1088, 690);
            Name = "FormMapper";
            Text = "Mapper";
            Load += FormMapper_Load;
            Resize += FormMapper_Resize;
            toolStrip1.ResumeLayout(false);
            toolStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMap).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ToolStrip toolStrip1;
        private ToolStripButton btnCsvImport;
        private ToolStripButton btnSaveMap;
        private ToolStripButton btnClearRows;
        private DataGridView dgvMap;
        private ToolStripButton btnSaveAsMap;
        private ToolStripButton btnDeleteMap;
        private Label labelStatus;
        private Label label2;
        public TextBox tbMapName;
    }
}