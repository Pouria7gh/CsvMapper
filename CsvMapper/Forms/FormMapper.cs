using CsvMapper.Data;
using CsvMapper.Entities;
using CsvMapper.Services;
using Sylvan.Data.Csv;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CsvMapper.Forms
{
    public partial class FormMapper : Form
    {
        private readonly MapService _mapService;
        private string _csvFilePath;

        public FormMapper(MapService mapService, string csvFilePath, int? mapId = null)
        {
            InitializeComponent();

            _mapService = mapService;
            _csvFilePath = csvFilePath;
            tbMapName.Tag = mapId;
        }

        private void FormMapper_Load(object sender, EventArgs e)
        {
            PrapareDgvCols();
        }

        #region startup
        private void PrapareDgvCols()
        {
            int colWidth = (this.Width / 2) - 50;

            var colSource = new DataGridViewTextBoxColumn()
            {
                Name = "SourceName",
                HeaderText = "Source name",
                Width = colWidth,
            };
            var colDestination = new DataGridViewTextBoxColumn()
            {
                Name = "DestinationName",
                HeaderText = "Destination name",
                Width = colWidth,
            };

            dgvMap.Columns.Add(colSource);
            dgvMap.Columns.Add(colDestination);

            fillDgvRows();
        }

        private void fillDgvRows()
        {
            if (tbMapName.Tag == null)
                return;

            dgvMap.Rows.Clear();

            var fields = _mapService.GetAllFieldValues((int)tbMapName.Tag);

            foreach ( var field in fields )
            {
                var row = new DataGridViewRow();
                row.Tag = field.Id;
                
                var sourceCell = new DataGridViewTextBoxCell() { Value = field.SourceName};
                var destinationCell = new DataGridViewTextBoxCell() { Value = field.DestinationName};

                row.Cells.Add(sourceCell);
                row.Cells.Add(destinationCell);

                dgvMap.Rows.Add(row);
            }
        }

        #endregion

        #region events
        private void btnCsvImport_Click(object sender, EventArgs e)
        {
            using (var form = new FormImportFromCsv())
            {
                form.tbCsvPath.Text = _csvFilePath ?? "";
                form.ShowDialog();

                if (form.DialogResult == DialogResult.OK)
                {
                    bool overrideRows = form.cbOverrideRows.Checked;
                    bool avoidDublication = form.cbAvoidDuplication.Checked;
                    bool useDefault = form.cbUseDefaultValues.Checked;

                    _csvFilePath = form.tbCsvPath.Text;

                    using var reader = CsvDataReader.Create(_csvFilePath, new CsvDataReaderOptions
                    {
                        HasHeaders = true,
                        Culture = CultureInfo.InvariantCulture
                    });

                    if (overrideRows)
                        dgvMap.Rows.Clear();

                    for (int i = 0; i < reader.FieldCount; i++)
                    {
                        var fieldName = reader.GetName(i).Trim();

                        if (avoidDublication)
                        {
                            bool exists = false;

                            for (int j = 0; j < dgvMap.Rows.Count; j++)
                            {
                                var cellValue = dgvMap.Rows[j].Cells[0].Value?.ToString().Trim();
                                if (cellValue == fieldName)
                                {
                                    exists = true;
                                    break;
                                }
                            }

                            if (exists)
                            {
                                continue;
                            }
                        }

                        if (useDefault)
                            dgvMap.Rows.Add(fieldName, fieldName);
                        else
                            dgvMap.Rows.Add(fieldName, "");
                    }
                }
                else if (!string.IsNullOrEmpty(form.tbCsvPath.Text))
                {
                    _csvFilePath = form.tbCsvPath.Text;
                }
            }
        }

        private void FormMapper_Resize(object sender, EventArgs e)
        {
            var colCount = dgvMap.Columns.Count;

            if (colCount == 0)
                return;


            var colWidth = (this.Width / colCount) - 50;

            for (int i = 0; i < colCount; i++)
            {
                dgvMap.Columns[i].Width = colWidth;
            }
        }

        private void btnClearRows_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show("Are you sure you want to delete all rows ?",
                                        "Confirm Delete", MessageBoxButtons.YesNo,
                                        MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                dgvMap.Rows.Clear();
            }
        }

        private void dgvMap_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Delete)
            {
                var selectedCell = dgvMap.CurrentCell;

                if (selectedCell == null)
                    return;

                var selectedRow = dgvMap.Rows[selectedCell.RowIndex];

                if (selectedRow == null || selectedRow.IsNewRow)
                    return;

                var result = MessageBox.Show("Are you sure you want to delete this row ?",
                                "Confirm Delete",
                                MessageBoxButtons.YesNo,
                                MessageBoxIcon.Warning);

                if (result == DialogResult.Yes)
                {
                    var fieldId = selectedRow.Tag;

                    if (fieldId == null)
                    {
                        dgvMap.Rows.Remove(selectedRow);
                    }
                    else
                    {
                        _mapService.DeleteFieldById((int)fieldId);
                        dgvMap.Rows.Remove(selectedRow);
                    }
                }
            }
        }

        private void btnSaveMap_Click(object sender, EventArgs e)
        {
            if (!validateStillEditing())
                return;

            if (!validateMapFields())
                return;

            if (!validateMapName(tbMapName.Text, (int?)tbMapName.Tag))
                return;

            if (tbMapName.Tag == null)
                createNewMap(tbMapName.Text);
            else
                updateMap();
        }

        private void btnSaveAsMap_Click(object sender, EventArgs e)
        {
            if (!validateStillEditing())
                return;

            if (!validateMapFields())
                return;

            using (var form = new FormSaveAs())
            {
                form.ShowDialog();

                var newMapName = form.tbMapName.Text.Trim();

                if (!validateMapName(newMapName, null))
                    return;

                createNewMap(newMapName, true);
            }
        }

        private void btnDeleteMap_Click(object sender, EventArgs e)
        {
            var id = (int?)tbMapName.Tag;

            if (!id.HasValue)
            {
                MessageBox.Show("You haven't created a map yet",
                                "No map to delete",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                return;
            }

            var mapName = _mapService.GetMapNameById((int)id);
            var result = MessageBox.Show($"Are you sure you want to Delete \"{mapName}\" ?",
                                        "Delete Confirmation",
                                        MessageBoxButtons.YesNo,
                                        MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                _mapService.DeleteMap((int)id);

                MessageBox.Show($"\"{mapName}\" Deleted",
                           "Map Deleted",
                           MessageBoxButtons.YesNo,
                           MessageBoxIcon.Warning);
                this.Close();
            }
        }

        #endregion

        #region Create/Update
        private void createNewMap(string mapName, bool saveAs = false)
        {
            var map = new Map();
            var fields = new List<Field>();
            map.Fields = fields;
            map.Name = mapName;

            foreach (DataGridViewRow row in dgvMap.Rows)
            {
                if (row.IsNewRow)
                    continue;

                var field = new Field()
                {
                    SourceName = row.Cells["SourceName"].Value?.ToString().Trim(),
                    DestinationName = row.Cells["DestinationName"].Value?.ToString().Trim(),
                };
                fields.Add(field);
            }

            _mapService.InsertMap(map);

            if (saveAs)
            {
                MessageBox.Show($"Saved as \"{mapName}\" successfully", "Map Saved",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
            }
            else
            {
                tbMapName.Tag = map.Id;

                fillDgvRows();

                MessageBox.Show("Saved successfully", "Map Saved",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
            }
        }

        private void updateMap()
        {
            var map = new Map()
            {
                Name = tbMapName.Text,
                Id = (int)tbMapName.Tag,
            };
            var fields = new List<Field>();
            map.Fields = fields;

            foreach (DataGridViewRow row in dgvMap.Rows)
            {
                if (row.IsNewRow)
                    continue;

                var field = new Field()
                {
                    SourceName = row.Cells["SourceName"].Value?.ToString().Trim(),
                    DestinationName = row.Cells["DestinationName"].Value?.ToString().Trim(),
                    MapId = (int)tbMapName.Tag,
                };

                if (row.Tag != null)
                    field.Id = (int)row.Tag;

                fields.Add(field);
            }

            _mapService.UpdateMap(map);

            var result = MessageBox.Show("Map Saved",
                                "Map saved",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);

            fillDgvRows();
        }

        #endregion

        #region Validations
        private bool validateMapFields()
        {
            bool foundEmpty = false;

            foreach (DataGridViewRow row in dgvMap.Rows)
            {
                if (row.IsNewRow)
                    continue;

                foreach (DataGridViewCell cell in row.Cells)
                {
                    if (string.IsNullOrEmpty(cell.Value?.ToString()))
                    {
                        foundEmpty = true;
                        break;
                    }
                }
                if (foundEmpty)
                    break;
            }

            if (foundEmpty)
            {
                MessageBox.Show("Please Fill every field",
                                "", MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                return false;
            }
            else
            {
                return true;
            }
        }

        private bool validateMapName(string mapName, int? mapId)
        {
            if (string.IsNullOrEmpty(mapName))
            {
                MessageBox.Show("Please Enter map name",
                                "",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                return false;
            }

            var mapNamesAndIds = _mapService.GetAllMapNamesAndIds();
            var nameExists = false;

            foreach (var nameId in mapNamesAndIds)
            {
                if (nameId.Name.ToLower() == mapName.ToLower() && nameId.Id != (int?)mapId)
                {
                    nameExists = true;
                    break;
                }
            }

            if (nameExists)
            {
                MessageBox.Show($"Map named \"{mapName}\" already exists please try again",
                                "Map name exists",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private bool validateStillEditing()
        {
            if (dgvMap.IsCurrentCellInEditMode)
            {
                MessageBox.Show("You are still editing. Press \"Tab\" or \"Enter\" to exit editing",
                                "Still Editing",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                return false;
            }
            else
            {
                return true;
            }
        }

        #endregion
    }
}
