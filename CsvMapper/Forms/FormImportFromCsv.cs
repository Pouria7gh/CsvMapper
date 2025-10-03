using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CsvMapper.Forms
{
    public partial class FormImportFromCsv : Form
    {
        private string _openFileDialogDirectory;
        public FormImportFromCsv()
        {
            InitializeComponent();
        }

        private void FormImportFromCsv_Load(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(tbCsvPath.Text))
            {
                _openFileDialogDirectory = Path.GetDirectoryName(tbCsvPath.Text);
            }
        }

        private void btnChooseFile_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(_openFileDialogDirectory))
                _openFileDialogDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);

            var openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "CSV files (*.csv)|*.csv|All files (*.*)|*.csv";
            openFileDialog.InitialDirectory = _openFileDialogDirectory;

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                var filePath = openFileDialog.FileName;
                _openFileDialogDirectory = Path.GetDirectoryName(filePath);

                tbCsvPath.Text = filePath;
            }
        }

        private void btnImport_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(tbCsvPath.Text))
            {
                MessageBox.Show("Please choose a file.", "", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void cbOverrideRows_CheckedChanged(object sender, EventArgs e)
        {
            cbAvoidDuplication.Checked = !cbOverrideRows.Checked;
            cbAvoidDuplication.Enabled = !cbOverrideRows.Checked;
        }
    }
}
