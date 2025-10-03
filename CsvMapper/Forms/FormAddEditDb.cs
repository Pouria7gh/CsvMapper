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
    public partial class FormAddEditDb : Form
    {
        public FormAddEditDb()
        {
            InitializeComponent();
        }

        private void btnAddEdit_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(tbDbName.Text))
            {
                MessageBox.Show("Please enter Database name",
                                "Empty database name",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrEmpty(tbConnectionString.Text))
            {
                MessageBox.Show("Please enter connection string",
                                "Empty connection string",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                return;
            }

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
