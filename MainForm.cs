using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using staffmanagement.Models;
using staffmanagement.Services;

namespace staffmanagement
{
    public partial class MainForm : Form
    {
        private readonly StorageService _storageService;
        private List<Record> _records;
        private readonly BindingSource _bindingSource;
        private Record? _editingRecord = null;

        // Colors for UI states
        private readonly Color _emeraldSave = Color.FromArgb(16, 185, 129);
        private readonly Color _emeraldSaveHover = Color.FromArgb(5, 150, 105);
        private readonly Color _indigoUpdate = Color.FromArgb(99, 102, 241);
        private readonly Color _indigoUpdateHover = Color.FromArgb(79, 70, 229);

        public MainForm()
        {
            InitializeComponent();
            _storageService = new StorageService();
            _records = new List<Record>();
            _bindingSource = new BindingSource();

            // Enable double buffering on DataGridView for butter-smooth scrolling
            EnableDoubleBuffer(dgvRecords);

            // Wire up event handlers
            Load += MainForm_Load;
            btnSave.Click += BtnSave_Click;
            btnClear.Click += BtnClear_Click;
            btnEdit.Click += BtnEdit_Click;
            btnDelete.Click += BtnDelete_Click;
            txtSearch.TextChanged += TxtSearch_TextChanged;

            // Setup button hover effects
            SetupHoverEffect(btnSave, _emeraldSave, _emeraldSaveHover);
            SetupHoverEffect(btnClear, Color.FromArgb(71, 85, 105), Color.FromArgb(51, 65, 85));
            SetupHoverEffect(btnEdit, Color.FromArgb(59, 130, 246), Color.FromArgb(37, 99, 235));
            SetupHoverEffect(btnDelete, Color.FromArgb(239, 68, 68), Color.FromArgb(220, 38, 38));
        }

        private void MainForm_Load(object? sender, EventArgs e)
        {
            // Set up dropdown list defaults
            cmbRole.SelectedIndex = 0;

            // Load records from persistence layer
            _records = _storageService.LoadRecords();

            // Set up Grid columns programmatically for cleaner control
            SetupDataGridViewColumns();

            // Bind data source
            _bindingSource.DataSource = _records;
            dgvRecords.DataSource = _bindingSource;

            // Perform initial calculations
            UpdateStatistics();
            ClearForm();
        }

        private void SetupDataGridViewColumns()
        {
            dgvRecords.AutoGenerateColumns = false;
            dgvRecords.Columns.Clear();

            // Full Name Column
            var colName = new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Name",
                HeaderText = "Name",
                Name = "colName",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                ReadOnly = true
            };
            dgvRecords.Columns.Add(colName);

            // Age Column
            var colAge = new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Age",
                HeaderText = "Age",
                Name = "colAge",
                Width = 90,
                ReadOnly = true
            };
            dgvRecords.Columns.Add(colAge);

            // Role Column
            var colRole = new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Role",
                HeaderText = "Role",
                Name = "colRole",
                Width = 140,
                ReadOnly = true
            };
            dgvRecords.Columns.Add(colRole);

            // Date Added Column
            var colCreatedAt = new DataGridViewTextBoxColumn
            {
                DataPropertyName = "CreatedAt",
                HeaderText = "Date Added",
                Name = "colCreatedAt",
                Width = 160,
                ReadOnly = true
            };
            dgvRecords.Columns.Add(colCreatedAt);

            // Customize Alignment
            if (colAge.DefaultCellStyle != null)
            {
                colAge.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }
            if (colAge.HeaderCell?.Style != null)
            {
                colAge.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }
            
            // Render nice DateTime format
            if (colCreatedAt.DefaultCellStyle != null)
            {
                colCreatedAt.DefaultCellStyle.Format = "yyyy-MM-dd HH:mm";
            }
        }

        private void BtnSave_Click(object? sender, EventArgs e)
        {
            // Input Validation
            string name = txtName.Text.Trim();
            int age = (int)numAge.Value;
            string? role = cmbRole.SelectedItem?.ToString();

            if (string.IsNullOrEmpty(name))
            {
                lblFormValidation.Text = "⚠️ Name cannot be empty.";
                txtName.Focus();
                return;
            }

            if (name.Length < 2)
            {
                lblFormValidation.Text = "⚠️ Name is too short.";
                txtName.Focus();
                return;
            }

            if (string.IsNullOrEmpty(role))
            {
                lblFormValidation.Text = "⚠️ Please select a role.";
                return;
            }

            lblFormValidation.Text = string.Empty; // clear validation

            if (_editingRecord == null)
            {
                // ADDING NEW
                var newRecord = new Record
                {
                    Name = name,
                    Age = age,
                    Role = role
                };
                _records.Add(newRecord);
            }
            else
            {
                // EDITING EXISTING
                var recordToUpdate = _records.FirstOrDefault(r => r.Id == _editingRecord.Id);
                if (recordToUpdate != null)
                {
                    recordToUpdate.Name = name;
                    recordToUpdate.Age = age;
                    recordToUpdate.Role = role;
                }
            }

            // Save to JSON
            _storageService.SaveRecords(_records);

            // Reload visual lists
            RefreshGridAndSearch();

            // Reset form UI
            ClearForm();

            // Refresh dashboards
            UpdateStatistics();
        }

        private void BtnClear_Click(object? sender, EventArgs e)
        {
            ClearForm();
        }

        private void BtnEdit_Click(object? sender, EventArgs e)
        {
            if (dgvRecords.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a record from the list to edit.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var selectedRecord = dgvRecords.SelectedRows[0].DataBoundItem as Record;
            if (selectedRecord != null)
            {
                _editingRecord = selectedRecord;

                // Populate Form
                txtName.Text = selectedRecord.Name;
                numAge.Value = Math.Clamp(selectedRecord.Age, numAge.Minimum, numAge.Maximum);
                
                // Select combobox index
                int index = cmbRole.FindStringExact(selectedRecord.Role);
                if (index >= 0)
                {
                    cmbRole.SelectedIndex = index;
                }
                else
                {
                    // Fallback if role is custom
                    cmbRole.Text = selectedRecord.Role;
                }

                // Update visual styling of Form Container to denote Edit Mode
                lblFormTitle.Text = "EDITING RECORD";
                btnSave.Text = "💾 Update Record";
                btnSave.BackColor = _indigoUpdate;
                
                // Update hover colors for Save Button in edit mode
                SetupHoverEffect(btnSave, _indigoUpdate, _indigoUpdateHover);
                
                lblFormValidation.Text = "✏️ Editing in progress...";
                lblFormValidation.ForeColor = Color.FromArgb(99, 102, 241);
                
                txtName.Focus();
            }
        }

        private void BtnDelete_Click(object? sender, EventArgs e)
        {
            if (dgvRecords.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a record from the list to delete.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var selectedRecord = dgvRecords.SelectedRows[0].DataBoundItem as Record;
            if (selectedRecord != null)
            {
                var dialogResult = MessageBox.Show(
                    $"Are you sure you want to permanently delete the record for {selectedRecord.Name}?",
                    "Confirm Deletion",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning
                );

                if (dialogResult == DialogResult.Yes)
                {
                    // If we are currently editing this record, reset the edit state
                    if (_editingRecord?.Id == selectedRecord.Id)
                    {
                        ClearForm();
                    }

                    // Delete
                    _records.Remove(selectedRecord);
                    _storageService.SaveRecords(_records);

                    RefreshGridAndSearch();
                    UpdateStatistics();
                }
            }
        }

        private void TxtSearch_TextChanged(object? sender, EventArgs e)
        {
            RefreshGridAndSearch();
        }

        private void RefreshGridAndSearch()
        {
            string query = txtSearch.Text.Trim().ToLower();

            if (string.IsNullOrEmpty(query))
            {
                _bindingSource.DataSource = _records;
            }
            else
            {
                var filtered = _records.Where(r => 
                    r.Name.ToLower().Contains(query) || 
                    r.Role.ToLower().Contains(query)
                ).ToList();
                _bindingSource.DataSource = filtered;
            }

            _bindingSource.ResetBindings(false);
        }

        private void ClearForm()
        {
            _editingRecord = null;
            txtName.Text = string.Empty;
            numAge.Value = 20;
            if (cmbRole.Items.Count > 0)
            {
                cmbRole.SelectedIndex = 0;
            }

            lblFormTitle.Text = "RECORD DETAILS";
            btnSave.Text = "💾 Save Record";
            btnSave.BackColor = _emeraldSave;
            SetupHoverEffect(btnSave, _emeraldSave, _emeraldSaveHover);

            lblFormValidation.Text = string.Empty;
            lblFormValidation.ForeColor = Color.FromArgb(239, 68, 68); // reset warning color to Red
        }

        private void UpdateStatistics()
        {
            int total = _records.Count;
            int students = _records.Count(r => r.Role.Equals("Student", StringComparison.OrdinalIgnoreCase));
            int staff = total - students;
            double avgAge = total > 0 ? _records.Average(r => r.Age) : 0;

            lblStatValueTotal.Text = total.ToString();
            lblStatValueStudents.Text = students.ToString();
            lblStatValueStaff.Text = staff.ToString();
            lblStatValueAge.Text = avgAge > 0 ? $"{avgAge:F1} yrs" : "0 yrs";
        }

        // Helper to enable double buffering on the DataGridView to avoid scrolling flickering
        private static void EnableDoubleBuffer(DataGridView dgv)
        {
            try
            {
                var type = dgv.GetType();
                var propertyInfo = type.GetProperty("DoubleBuffered", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
                propertyInfo?.SetValue(dgv, true, null);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Could not enable double buffering: {ex.Message}");
            }
        }

        // Setup hover transitions
        private void SetupHoverEffect(Button btn, Color normalColor, Color hoverColor)
        {
            // Clear existing handlers if they exist (we can just add them, but since we re-subscribe during ClearForm for btnSave, let's clear them)
            // C# event delegates can be removed using -=, but since they are anonymous lambdas we can use a helper or assign them directly once.
            // Let's remove and re-assign securely by storing the handlers, or simply assign them once on creation.
            // Since we know the normal and hover colors for all buttons except btnSave are static, we only need to dynamically re-wire btnSave.
            // To keep it simple and clean, let's use the Tag property to store the current colors and use a shared handler!
            
            btn.Tag = new ColorTuple(normalColor, hoverColor);
            
            // Unsubscribe first to avoid multiple invocations
            btn.MouseEnter -= Button_MouseEnter;
            btn.MouseLeave -= Button_MouseLeave;

            btn.MouseEnter += Button_MouseEnter;
            btn.MouseLeave += Button_MouseLeave;
            
            // Set initial state
            btn.BackColor = normalColor;
        }

        private void Button_MouseEnter(object? sender, EventArgs e)
        {
            if (sender is Button btn && btn.Tag is ColorTuple colors)
            {
                btn.BackColor = colors.Hover;
            }
        }

        private void Button_MouseLeave(object? sender, EventArgs e)
        {
            if (sender is Button btn && btn.Tag is ColorTuple colors)
            {
                btn.BackColor = colors.Normal;
            }
        }

        private class ColorTuple
        {
            public Color Normal { get; }
            public Color Hover { get; }

            public ColorTuple(Color normal, Color hover)
            {
                Normal = normal;
                Hover = hover;
            }
        }
    }
}
