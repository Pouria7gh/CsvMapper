using CsvMapper.Entities;
using CsvMapper.Services;
using Microsoft.Extensions.DependencyInjection;
using MySqlConnector;
using Sylvan.Data.Csv;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CsvMapper.Forms
{
    public partial class FormMain : Form
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly MapService _mapService;
        private readonly DestinationDbService _destinationDbService;

        public FormMain(IServiceProvider serviceProvider,
                        MapService mapService,
                        DestinationDbService destinationDbService)
        {
            InitializeComponent();
            _serviceProvider = serviceProvider;
            _mapService = mapService;
            _destinationDbService = destinationDbService;
        }

        private void btnAddMap_Click(object sender, EventArgs e)
        {
            var mapService = _serviceProvider.GetRequiredService<MapService>();

            using (var formMapper = new FormMapper(mapService, tbFile.Text))
            {
                formMapper.ShowDialog();
            }
            fillCbMap();
        }

        private void FormMain_Load(object sender, EventArgs e)
        {
            fillCbMap();
            fillCbDb();
        }

        private void fillCbMap()
        {
            var maps = _mapService.GetAll();

            cbMap.DataSource = maps;
            cbMap.DisplayMember = "Name";
            cbMap.ValueMember = "Id";
        }

        private async Task fillCbDb()
        {
            cbDatabase.DataSource = await _destinationDbService.GetAllAsync();
            cbDatabase.DisplayMember = "Name";
            cbDatabase.ValueMember = "Id";
        }

        private void btnMapDelete_Click(object sender, EventArgs e)
        {
            var mapName = cbMap.Text;
            var mapValue = cbMap.SelectedValue;

            if (string.IsNullOrEmpty(mapName) || mapValue == null)
            {
                MessageBox.Show("No map selected", "No map",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var result = MessageBox.Show($"Are you sure you want to delete \"{mapName}\"",
                                        "Delete Confirmation",
                                        MessageBoxButtons.YesNo,
                                        MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                _mapService.DeleteMap((int)mapValue);

                MessageBox.Show($"Map \"{mapName}\" Deleted", "Map Deleted",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);
                fillCbMap();
            }
        }

        private void btnEditMap_Click(object sender, EventArgs e)
        {
            var mapName = cbMap.Text;
            var mapId = cbMap.SelectedValue;

            if (string.IsNullOrEmpty(mapName) || mapId == null)
            {
                MessageBox.Show("No map selected", "No map",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var mapService = _serviceProvider.GetRequiredService<MapService>();

            using (var formMapper = new FormMapper(mapService, tbFile.Text, (int)mapId))
            {
                formMapper.tbMapName.Text = mapName;
                formMapper.ShowDialog();
            }
            fillCbMap();
        }

        private void btnAddDatabase_Click(object sender, EventArgs e)
        {
            using (var form = new FormAddEditDb())
            {
                form.Text = "Add database";
                form.btnAddEdit.Text = "Add";
                form.ShowDialog();

                if (form.DialogResult == DialogResult.OK)
                {
                    var destDb = new DestinationDb()
                    {
                        Name = form.tbDbName.Text,
                        ConnectionString = form.tbConnectionString.Text,
                    };
                    _destinationDbService.InsertDestDb(destDb);
                    MessageBox.Show("Database added successfully",
                            "Database Added",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
                    fillCbDb();
                }
            }
        }

        private void btnEditDatabase_Click(object sender, EventArgs e)
        {
            var destDbId = cbDatabase.SelectedValue;

            if (destDbId == null)
            {
                MessageBox.Show("Please select a database",
                            "No Database Selected",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
                return;
            }

            using (var form = new FormAddEditDb())
            {
                form.Text = "Edit database";
                form.btnAddEdit.Text = "Edit";

                var destDb = _destinationDbService.GetDestDbById((int)destDbId);

                if (destDb == null)
                {
                    return;
                }

                form.tbDbName.Text = destDb.Name ?? "";
                form.tbConnectionString.Text = destDb.ConnectionString ?? "";

                form.ShowDialog();

                if (form.DialogResult == DialogResult.OK)
                {
                    destDb.Name = form.tbDbName.Text;
                    destDb.ConnectionString = form.tbConnectionString.Text;

                    _destinationDbService.UpdateDestDb(destDb);

                    fillCbDb();

                    MessageBox.Show("Database updated successfully",
                            "Database Updated",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
                }
            }
        }

        private void btnDeleteDatabase_Click(object sender, EventArgs e)
        {
            var destDbId = cbDatabase.SelectedValue;

            if (destDbId == null)
            {
                MessageBox.Show("Please select a database",
                            "No Database Selected",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
                return;
            }

            var result = MessageBox.Show($"Are you sure you want to delete \"{cbDatabase.Text}\" database ?",
                                "Delete Confirmation",
                                MessageBoxButtons.YesNo,
                                MessageBoxIcon.Warning);
            if (result == DialogResult.Yes)
            {
                _destinationDbService.DeleteDestDbById((int)destDbId);

                fillCbDb();

                MessageBox.Show("Database Deleted Successfully",
                            "Database Deleted",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
            }
        }

        private void btnChooseFile_Click(object sender, EventArgs e)
        {
            var openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "CSV files (*.csv)|*.csv|All files (*.*)|*.csv";
            openFileDialog.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                var filePath = openFileDialog.FileName;

                tbFile.Text = filePath;
            }
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            var databaseId = cbDatabase.SelectedValue;
            if (databaseId == null)
            {
                MessageBox.Show("Please select a database",
                                "No database selected",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                return;
            }

            var mapId = cbMap.SelectedValue;
            if (mapId == null)
            {
                MessageBox.Show("Please select a map",
                                "No map selected",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                return;
            }

            var filePath = tbFile.Text;
            if (string.IsNullOrEmpty(filePath))
            {
                MessageBox.Show("Please select a file",
                                "No file selected",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                return;
            }

            var map = _mapService.GetMapById((int)mapId);
            var database = _destinationDbService.GetDestDbById((int)databaseId);

            if (map == null)
                return;
            if (database == null)
                return;

            importToMariaDb(database, map, filePath);
        }

        private async Task importToMariaDb(DestinationDb database, Map map, string filePath)
        {
            using var reader = CsvDataReader.Create(filePath, new CsvDataReaderOptions
            {
                HasHeaders = true,
                Culture = CultureInfo.InvariantCulture
            });
            
            var dbColNames = map.Fields.Select(x => x.DestinationName).ToList();
            var csvColNames = map.Fields.Select(x => x.SourceName).ToList();
            var batchSize = 10000;
            var batches = new List<string>();
            var startTime = DateTime.Now;
            
            bool fileEndOfFile = false;
            
            while (!fileEndOfFile)
            {
                var rows = new List<string>();
            
                for (int i = 0; i < batchSize; i++)
                {
                    if (!reader.Read())
                    {
                        fileEndOfFile = true;
                        break;
                    }
            
                    var values = new List<string>();
                    foreach (var colName in csvColNames)
                    {
                        var value = reader[colName]?.ToString() ?? string.Empty;
                        values.Add($"'{MySqlHelper.EscapeString(value)}'");
                    }
            
                    rows.Add("(" + string.Join(", ", values) + ")");
                }
            
                if (rows.Count > 0)
                {
                    var sb = new StringBuilder();
                    sb.Append("INSERT INTO Test (");
                    sb.Append(string.Join(",", dbColNames));
                    sb.Append(") VALUES ");
                    sb.Append(string.Join(", ", rows));
                    sb.Append(";");
                    batches.Add(sb.ToString());
                }
            }
            
            try
            {
                using var conn = new MySqlConnection(database.ConnectionString);
                conn.Open();

                using var tran = conn.BeginTransaction();

                using var cmd = conn.CreateCommand();
                cmd.Transaction = tran;

                foreach (var batch in batches)
                {
                    cmd.CommandText = batch;
                    await cmd.ExecuteNonQueryAsync();
                }

                await tran.CommitAsync();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
            }

            var endTime = DateTime.Now;
            MessageBox.Show($"{endTime - startTime}");


        }
    }
}
