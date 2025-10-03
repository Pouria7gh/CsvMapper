namespace CsvMapper.Forms
{
    partial class FormSaveAs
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
            tbMapName = new TextBox();
            labelMapName = new Label();
            btnSave = new Button();
            SuspendLayout();
            // 
            // tbMapName
            // 
            tbMapName.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            tbMapName.Location = new Point(12, 81);
            tbMapName.Name = "tbMapName";
            tbMapName.Size = new Size(577, 34);
            tbMapName.TabIndex = 0;
            // 
            // labelMapName
            // 
            labelMapName.AutoSize = true;
            labelMapName.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelMapName.Location = new Point(12, 30);
            labelMapName.Name = "labelMapName";
            labelMapName.Size = new Size(293, 28);
            labelMapName.TabIndex = 1;
            labelMapName.Text = "Enter a name for your new map :";
            // 
            // btnSave
            // 
            btnSave.Location = new Point(486, 164);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(112, 34);
            btnSave.TabIndex = 2;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // FormSaveAs
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(610, 212);
            Controls.Add(btnSave);
            Controls.Add(labelMapName);
            Controls.Add(tbMapName);
            MaximizeBox = false;
            Name = "FormSaveAs";
            Text = "New map name";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button btnSave;
        public TextBox tbMapName;
        public Label labelMapName;
    }
}