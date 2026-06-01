namespace staffmanagement
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            
            pnlHeader = new Panel();
            lblHeaderSubtitle = new Label();
            lblHeaderTitle = new Label();
            pnlSearchContainer = new Panel();
            txtSearch = new TextBox();
            lblSearchIcon = new Label();
            pnlStats = new TableLayoutPanel();
            pnlStat1 = new Panel();
            lblStatValueTotal = new Label();
            lblStatLabelTotal = new Label();
            pnlStat2 = new Panel();
            lblStatValueStudents = new Label();
            lblStatLabelStudents = new Label();
            pnlStat3 = new Panel();
            lblStatValueStaff = new Label();
            lblStatLabelStaff = new Label();
            pnlStat4 = new Panel();
            lblStatValueAge = new Label();
            lblStatLabelAge = new Label();
            mainTable = new TableLayoutPanel();
            pnlForm = new Panel();
            lblFormValidation = new Label();
            btnClear = new Button();
            btnSave = new Button();
            cmbRole = new ComboBox();
            lblRole = new Label();
            numAge = new NumericUpDown();
            lblAge = new Label();
            txtName = new TextBox();
            lblName = new Label();
            lblFormTitle = new Label();
            pnlGrid = new Panel();
            dgvRecords = new DataGridView();
            pnlGridActions = new FlowLayoutPanel();
            btnEdit = new Button();
            btnDelete = new Button();
            
            pnlHeader.SuspendLayout();
            pnlSearchContainer.SuspendLayout();
            pnlStats.SuspendLayout();
            pnlStat1.SuspendLayout();
            pnlStat2.SuspendLayout();
            pnlStat3.SuspendLayout();
            pnlStat4.SuspendLayout();
            mainTable.SuspendLayout();
            pnlForm.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numAge).BeginInit();
            pnlGrid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRecords).BeginInit();
            pnlGridActions.SuspendLayout();
            SuspendLayout();
            
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(30, 41, 59);
            pnlHeader.Controls.Add(lblHeaderSubtitle);
            pnlHeader.Controls.Add(lblHeaderTitle);
            pnlHeader.Controls.Add(pnlSearchContainer);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Padding = new Padding(20, 15, 20, 15);
            pnlHeader.Size = new Size(1100, 80);
            pnlHeader.TabIndex = 0;
            // 
            // lblHeaderSubtitle
            // 
            lblHeaderSubtitle.AutoSize = true;
            lblHeaderSubtitle.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            lblHeaderSubtitle.ForeColor = Color.FromArgb(148, 163, 184);
            lblHeaderSubtitle.Location = new Point(22, 43);
            lblHeaderSubtitle.Name = "lblHeaderSubtitle";
            lblHeaderSubtitle.Size = new Size(157, 15);
            lblHeaderSubtitle.TabIndex = 2;
            lblHeaderSubtitle.Text = "Enterprise Record Directory";
            // 
            // lblHeaderTitle
            // 
            lblHeaderTitle.AutoSize = true;
            lblHeaderTitle.Font = new Font("Segoe UI Semibold", 16F, FontStyle.Bold, GraphicsUnit.Point);
            lblHeaderTitle.ForeColor = Color.FromArgb(248, 250, 252);
            lblHeaderTitle.Location = new Point(20, 13);
            lblHeaderTitle.Name = "lblHeaderTitle";
            lblHeaderTitle.Size = new Size(295, 30);
            lblHeaderTitle.TabIndex = 1;
            lblHeaderTitle.Text = "⚡ STAFF & STUDENT PORTAL";
            // 
            // pnlSearchContainer
            // 
            pnlSearchContainer.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pnlSearchContainer.BackColor = Color.FromArgb(51, 65, 85);
            pnlSearchContainer.Controls.Add(txtSearch);
            pnlSearchContainer.Controls.Add(lblSearchIcon);
            pnlSearchContainer.Location = new Point(780, 20);
            pnlSearchContainer.Name = "pnlSearchContainer";
            pnlSearchContainer.Size = new Size(300, 40);
            pnlSearchContainer.TabIndex = 0;
            // 
            // txtSearch
            // 
            txtSearch.BackColor = Color.FromArgb(51, 65, 85);
            txtSearch.BorderStyle = BorderStyle.None;
            txtSearch.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point);
            txtSearch.ForeColor = Color.FromArgb(248, 250, 252);
            txtSearch.Location = new Point(38, 10);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Search Name or Role...";
            txtSearch.Size = new Size(250, 20);
            txtSearch.TabIndex = 1;
            // 
            // lblSearchIcon
            // 
            lblSearchIcon.AutoSize = true;
            lblSearchIcon.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point);
            lblSearchIcon.ForeColor = Color.FromArgb(148, 163, 184);
            lblSearchIcon.Location = new Point(10, 9);
            lblSearchIcon.Name = "lblSearchIcon";
            lblSearchIcon.Size = new Size(25, 21);
            lblSearchIcon.TabIndex = 0;
            lblSearchIcon.Text = "🔍";
            // 
            // pnlStats
            // 
            pnlStats.ColumnCount = 4;
            pnlStats.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            pnlStats.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            pnlStats.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            pnlStats.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            pnlStats.Controls.Add(pnlStat1, 0, 0);
            pnlStats.Controls.Add(pnlStat2, 1, 0);
            pnlStats.Controls.Add(pnlStat3, 2, 0);
            pnlStats.Controls.Add(pnlStat4, 3, 0);
            pnlStats.Dock = DockStyle.Top;
            pnlStats.Location = new Point(0, 80);
            pnlStats.Name = "pnlStats";
            pnlStats.Padding = new Padding(15, 15, 15, 10);
            pnlStats.RowCount = 1;
            pnlStats.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            pnlStats.Size = new Size(1100, 110);
            pnlStats.TabIndex = 1;
            // 
            // pnlStat1
            // 
            pnlStat1.BackColor = Color.FromArgb(30, 41, 59);
            pnlStat1.Controls.Add(lblStatValueTotal);
            pnlStat1.Controls.Add(lblStatLabelTotal);
            pnlStat1.Dock = DockStyle.Fill;
            pnlStat1.Location = new Point(18, 18);
            pnlStat1.Margin = new Padding(3, 3, 10, 3);
            pnlStat1.Name = "pnlStat1";
            pnlStat1.Padding = new Padding(15, 10, 15, 10);
            pnlStat1.Size = new Size(254, 79);
            pnlStat1.TabIndex = 0;
            // 
            // lblStatValueTotal
            // 
            lblStatValueTotal.AutoSize = true;
            lblStatValueTotal.Font = new Font("Segoe UI Semibold", 22F, FontStyle.Bold, GraphicsUnit.Point);
            lblStatValueTotal.ForeColor = Color.FromArgb(59, 130, 246);
            lblStatValueTotal.Location = new Point(15, 5);
            lblStatValueTotal.Name = "lblStatValueTotal";
            lblStatValueTotal.Size = new Size(34, 41);
            lblStatValueTotal.TabIndex = 1;
            lblStatValueTotal.Text = "0";
            // 
            // lblStatLabelTotal
            // 
            lblStatLabelTotal.AutoSize = true;
            lblStatLabelTotal.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            lblStatLabelTotal.ForeColor = Color.FromArgb(148, 163, 184);
            lblStatLabelTotal.Location = new Point(16, 49);
            lblStatLabelTotal.Name = "lblStatLabelTotal";
            lblStatLabelTotal.Size = new Size(78, 15);
            lblStatLabelTotal.TabIndex = 0;
            lblStatLabelTotal.Text = "Total Records";
            // 
            // pnlStat2
            // 
            pnlStat2.BackColor = Color.FromArgb(30, 41, 59);
            pnlStat2.Controls.Add(lblStatValueStudents);
            pnlStat2.Controls.Add(lblStatLabelStudents);
            pnlStat2.Dock = DockStyle.Fill;
            pnlStat2.Location = new Point(285, 18);
            pnlStat2.Margin = new Padding(3, 3, 10, 3);
            pnlStat2.Name = "pnlStat2";
            pnlStat2.Padding = new Padding(15, 10, 15, 10);
            pnlStat2.Size = new Size(254, 79);
            pnlStat2.TabIndex = 1;
            // 
            // lblStatValueStudents
            // 
            lblStatValueStudents.AutoSize = true;
            lblStatValueStudents.Font = new Font("Segoe UI Semibold", 22F, FontStyle.Bold, GraphicsUnit.Point);
            lblStatValueStudents.ForeColor = Color.FromArgb(16, 185, 129);
            lblStatValueStudents.Location = new Point(15, 5);
            lblStatValueStudents.Name = "lblStatValueStudents";
            lblStatValueStudents.Size = new Size(34, 41);
            lblStatValueStudents.TabIndex = 1;
            lblStatValueStudents.Text = "0";
            // 
            // lblStatLabelStudents
            // 
            lblStatLabelStudents.AutoSize = true;
            lblStatLabelStudents.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            lblStatLabelStudents.ForeColor = Color.FromArgb(148, 163, 184);
            lblStatLabelStudents.Location = new Point(16, 49);
            lblStatLabelStudents.Name = "lblStatLabelStudents";
            lblStatLabelStudents.Size = new Size(82, 15);
            lblStatLabelStudents.TabIndex = 0;
            lblStatLabelStudents.Text = "Total Students";
            // 
            // pnlStat3
            // 
            pnlStat3.BackColor = Color.FromArgb(30, 41, 59);
            pnlStat3.Controls.Add(lblStatValueStaff);
            pnlStat3.Controls.Add(lblStatLabelStaff);
            pnlStat3.Dock = DockStyle.Fill;
            pnlStat3.Location = new Point(552, 18);
            pnlStat3.Margin = new Padding(3, 3, 10, 3);
            pnlStat3.Name = "pnlStat3";
            pnlStat3.Padding = new Padding(15, 10, 15, 10);
            pnlStat3.Size = new Size(254, 79);
            pnlStat3.TabIndex = 2;
            // 
            // lblStatValueStaff
            // 
            lblStatValueStaff.AutoSize = true;
            lblStatValueStaff.Font = new Font("Segoe UI Semibold", 22F, FontStyle.Bold, GraphicsUnit.Point);
            lblStatValueStaff.ForeColor = Color.FromArgb(99, 102, 241);
            lblStatValueStaff.Location = new Point(15, 5);
            lblStatValueStaff.Name = "lblStatValueStaff";
            lblStatValueStaff.Size = new Size(34, 41);
            lblStatValueStaff.TabIndex = 1;
            lblStatValueStaff.Text = "0";
            // 
            // lblStatLabelStaff
            // 
            lblStatLabelStaff.AutoSize = true;
            lblStatLabelStaff.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            lblStatLabelStaff.ForeColor = Color.FromArgb(148, 163, 184);
            lblStatLabelStaff.Location = new Point(16, 49);
            lblStatLabelStaff.Name = "lblStatLabelStaff";
            lblStatLabelStaff.Size = new Size(60, 15);
            lblStatLabelStaff.TabIndex = 0;
            lblStatLabelStaff.Text = "Total Staff";
            // 
            // pnlStat4
            // 
            pnlStat4.BackColor = Color.FromArgb(30, 41, 59);
            pnlStat4.Controls.Add(lblStatValueAge);
            pnlStat4.Controls.Add(lblStatLabelAge);
            pnlStat4.Dock = DockStyle.Fill;
            pnlStat4.Location = new Point(819, 18);
            pnlStat4.Margin = new Padding(3, 3, 3, 3);
            pnlStat4.Name = "pnlStat4";
            pnlStat4.Padding = new Padding(15, 10, 15, 10);
            pnlStat4.Size = new Size(263, 79);
            pnlStat4.TabIndex = 3;
            // 
            // lblStatValueAge
            // 
            lblStatValueAge.AutoSize = true;
            lblStatValueAge.Font = new Font("Segoe UI Semibold", 22F, FontStyle.Bold, GraphicsUnit.Point);
            lblStatValueAge.ForeColor = Color.FromArgb(245, 158, 11);
            lblStatValueAge.Location = new Point(15, 5);
            lblStatValueAge.Name = "lblStatValueAge";
            lblStatValueAge.Size = new Size(34, 41);
            lblStatValueAge.TabIndex = 1;
            lblStatValueAge.Text = "0";
            // 
            // lblStatLabelAge
            // 
            lblStatLabelAge.AutoSize = true;
            lblStatLabelAge.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            lblStatLabelAge.ForeColor = Color.FromArgb(148, 163, 184);
            lblStatLabelAge.Location = new Point(16, 49);
            lblStatLabelAge.Name = "lblStatLabelAge";
            lblStatLabelAge.Size = new Size(74, 15);
            lblStatLabelAge.TabIndex = 0;
            lblStatLabelAge.Text = "Average Age";
            // 
            // mainTable
            // 
            mainTable.ColumnCount = 2;
            mainTable.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 360F));
            mainTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            mainTable.Controls.Add(pnlForm, 0, 0);
            mainTable.Controls.Add(pnlGrid, 1, 0);
            mainTable.Dock = DockStyle.Fill;
            mainTable.Location = new Point(0, 190);
            mainTable.Name = "mainTable";
            mainTable.Padding = new Padding(15, 0, 15, 15);
            mainTable.RowCount = 1;
            mainTable.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            mainTable.Size = new Size(1100, 510);
            mainTable.TabIndex = 2;
            // 
            // pnlForm
            // 
            pnlForm.BackColor = Color.FromArgb(30, 41, 59);
            pnlForm.Controls.Add(lblFormValidation);
            pnlForm.Controls.Add(btnClear);
            pnlForm.Controls.Add(btnSave);
            pnlForm.Controls.Add(cmbRole);
            pnlForm.Controls.Add(lblRole);
            pnlForm.Controls.Add(numAge);
            pnlForm.Controls.Add(lblAge);
            pnlForm.Controls.Add(txtName);
            pnlForm.Controls.Add(lblName);
            pnlForm.Controls.Add(lblFormTitle);
            pnlForm.Dock = DockStyle.Fill;
            pnlForm.Location = new Point(15, 3);
            pnlForm.Margin = new Padding(0, 3, 10, 3);
            pnlForm.Name = "pnlForm";
            pnlForm.Padding = new Padding(20);
            pnlForm.Size = new Size(350, 489);
            pnlForm.TabIndex = 0;
            // 
            // lblFormValidation
            // 
            lblFormValidation.AutoSize = true;
            lblFormValidation.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            lblFormValidation.ForeColor = Color.FromArgb(239, 68, 68);
            lblFormValidation.Location = new Point(20, 320);
            lblFormValidation.Name = "lblFormValidation";
            lblFormValidation.Size = new Size(0, 15);
            lblFormValidation.TabIndex = 9;
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.FromArgb(71, 85, 105);
            btnClear.Cursor = Cursors.Hand;
            btnClear.FlatAppearance.BorderSize = 0;
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point);
            btnClear.ForeColor = Color.FromArgb(248, 250, 252);
            btnClear.Location = new Point(20, 410);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(310, 38);
            btnClear.TabIndex = 8;
            btnClear.Text = "🧹 Clear Form";
            btnClear.UseVisualStyleBackColor = false;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.FromArgb(16, 185, 129);
            btnSave.Cursor = Cursors.Hand;
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold, GraphicsUnit.Point);
            btnSave.ForeColor = Color.FromArgb(248, 250, 252);
            btnSave.Location = new Point(20, 355);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(310, 45);
            btnSave.TabIndex = 7;
            btnSave.Text = "💾 Save Record";
            btnSave.UseVisualStyleBackColor = false;
            // 
            // cmbRole
            // 
            cmbRole.BackColor = Color.FromArgb(51, 65, 85);
            cmbRole.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRole.FlatStyle = FlatStyle.Flat;
            cmbRole.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point);
            cmbRole.ForeColor = Color.FromArgb(248, 250, 252);
            cmbRole.FormattingEnabled = true;
            cmbRole.Items.AddRange(new object[] { "Student", "Teacher", "Administrator", "Developer", "Manager", "Intern" });
            cmbRole.Location = new Point(20, 260);
            cmbRole.Name = "cmbRole";
            cmbRole.Size = new Size(310, 28);
            cmbRole.TabIndex = 6;
            // 
            // lblRole
            // 
            lblRole.AutoSize = true;
            lblRole.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold, GraphicsUnit.Point);
            lblRole.ForeColor = Color.FromArgb(148, 163, 184);
            lblRole.Location = new Point(20, 235);
            lblRole.Name = "lblRole";
            lblRole.Size = new Size(34, 17);
            lblRole.TabIndex = 5;
            lblRole.Text = "Role";
            // 
            // numAge
            // 
            numAge.BackColor = Color.FromArgb(51, 65, 85);
            numAge.BorderStyle = BorderStyle.FixedSingle;
            numAge.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point);
            numAge.ForeColor = Color.FromArgb(248, 250, 252);
            numAge.Location = new Point(20, 180);
            numAge.Maximum = new decimal(new int[] { 120, 0, 0, 0 });
            numAge.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numAge.Name = "numAge";
            numAge.Size = new Size(310, 27);
            numAge.TabIndex = 4;
            numAge.Value = new decimal(new int[] { 20, 0, 0, 0 });
            // 
            // lblAge
            // 
            lblAge.AutoSize = true;
            lblAge.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold, GraphicsUnit.Point);
            lblAge.ForeColor = Color.FromArgb(148, 163, 184);
            lblAge.Location = new Point(20, 155);
            lblAge.Name = "lblAge";
            lblAge.Size = new Size(32, 17);
            lblAge.TabIndex = 3;
            lblAge.Text = "Age";
            // 
            // txtName
            // 
            txtName.BackColor = Color.FromArgb(51, 65, 85);
            txtName.BorderStyle = BorderStyle.FixedSingle;
            txtName.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point);
            txtName.ForeColor = Color.FromArgb(248, 250, 252);
            txtName.Location = new Point(20, 105);
            txtName.Name = "txtName";
            txtName.Size = new Size(310, 27);
            txtName.TabIndex = 2;
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold, GraphicsUnit.Point);
            lblName.ForeColor = Color.FromArgb(148, 163, 184);
            lblName.Location = new Point(20, 80);
            lblName.Name = "lblName";
            lblName.Size = new Size(69, 17);
            lblName.TabIndex = 1;
            lblName.Text = "Full Name";
            // 
            // lblFormTitle
            // 
            lblFormTitle.AutoSize = true;
            lblFormTitle.Font = new Font("Segoe UI Semibold", 13F, FontStyle.Bold, GraphicsUnit.Point);
            lblFormTitle.ForeColor = Color.FromArgb(248, 250, 252);
            lblFormTitle.Location = new Point(20, 20);
            lblFormTitle.Name = "lblFormTitle";
            lblFormTitle.Size = new Size(153, 25);
            lblFormTitle.TabIndex = 0;
            lblFormTitle.Text = "RECORD DETAILS";
            // 
            // pnlGrid
            // 
            pnlGrid.Controls.Add(dgvRecords);
            pnlGrid.Controls.Add(pnlGridActions);
            pnlGrid.Dock = DockStyle.Fill;
            pnlGrid.Location = new Point(378, 3);
            pnlGrid.Name = "pnlGrid";
            pnlGrid.Size = new Size(707, 489);
            pnlGrid.TabIndex = 1;
            // 
            // dgvRecords
            // 
            dgvRecords.AllowUserToAddRows = false;
            dgvRecords.AllowUserToDeleteRows = false;
            dgvRecords.AllowUserToResizeRows = false;
            dgvRecords.BackgroundColor = Color.FromArgb(30, 41, 59);
            dgvRecords.BorderStyle = BorderStyle.None;
            dgvRecords.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvRecords.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(51, 65, 85);
            dataGridViewCellStyle1.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold, GraphicsUnit.Point);
            dataGridViewCellStyle1.ForeColor = Color.FromArgb(248, 250, 252);
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(51, 65, 85);
            dataGridViewCellStyle1.SelectionForeColor = Color.FromArgb(248, 250, 252);
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvRecords.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvRecords.ColumnHeadersHeight = 40;
            dgvRecords.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(30, 41, 59);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(248, 250, 252);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(79, 70, 229);
            dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(255, 255, 255);
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvRecords.DefaultCellStyle = dataGridViewCellStyle2;
            dgvRecords.Dock = DockStyle.Fill;
            dgvRecords.EnableHeadersVisualStyles = false;
            dgvRecords.GridColor = Color.FromArgb(51, 65, 85);
            dgvRecords.Location = new Point(0, 0);
            dgvRecords.MultiSelect = false;
            dgvRecords.Name = "dgvRecords";
            dgvRecords.ReadOnly = true;
            dgvRecords.RowHeadersVisible = false;
            dataGridViewCellStyle3.BackColor = Color.FromArgb(30, 41, 59);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(248, 250, 252);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(79, 70, 229);
            dataGridViewCellStyle3.SelectionForeColor = Color.White;
            dgvRecords.RowsDefaultCellStyle = dataGridViewCellStyle3;
            dgvRecords.RowTemplate.Height = 40;
            dgvRecords.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRecords.Size = new Size(707, 439);
            dgvRecords.TabIndex = 0;
            // 
            // pnlGridActions
            // 
            pnlGridActions.BackColor = Color.FromArgb(15, 23, 42);
            pnlGridActions.Controls.Add(btnEdit);
            pnlGridActions.Controls.Add(btnDelete);
            pnlGridActions.Dock = DockStyle.Bottom;
            pnlGridActions.FlowDirection = FlowDirection.RightToLeft;
            pnlGridActions.Location = new Point(0, 439);
            pnlGridActions.Name = "pnlGridActions";
            pnlGridActions.Padding = new Padding(0, 10, 0, 0);
            pnlGridActions.Size = new Size(707, 50);
            pnlGridActions.TabIndex = 1;
            // 
            // btnEdit
            // 
            btnEdit.BackColor = Color.FromArgb(59, 130, 246);
            btnEdit.Cursor = Cursors.Hand;
            btnEdit.FlatAppearance.BorderSize = 0;
            btnEdit.FlatStyle = FlatStyle.Flat;
            btnEdit.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point);
            btnEdit.ForeColor = Color.FromArgb(248, 250, 252);
            btnEdit.Location = new Point(557, 10);
            btnEdit.Margin = new Padding(5, 0, 0, 0);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(150, 38);
            btnEdit.TabIndex = 0;
            btnEdit.Text = "✏️ Edit Selected";
            btnEdit.UseVisualStyleBackColor = false;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.FromArgb(239, 68, 68);
            btnDelete.Cursor = Cursors.Hand;
            btnDelete.FlatAppearance.BorderSize = 0;
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point);
            btnDelete.ForeColor = Color.FromArgb(248, 250, 252);
            btnDelete.Location = new Point(402, 10);
            btnDelete.Margin = new Padding(5, 0, 0, 0);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(150, 38);
            btnDelete.TabIndex = 1;
            btnDelete.Text = "🗑️ Delete Selected";
            btnDelete.UseVisualStyleBackColor = false;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 19F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(15, 23, 42);
            ClientSize = new Size(1100, 700);
            Controls.Add(mainTable);
            Controls.Add(pnlStats);
            Controls.Add(pnlHeader);
            Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point);
            ForeColor = Color.FromArgb(248, 250, 252);
            MinimumSize = new Size(960, 600);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Staff & Student Hub - Dashboard";
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlSearchContainer.ResumeLayout(false);
            pnlSearchContainer.PerformLayout();
            pnlStats.ResumeLayout(false);
            pnlStat1.ResumeLayout(false);
            pnlStat1.PerformLayout();
            pnlStat2.ResumeLayout(false);
            pnlStat2.PerformLayout();
            pnlStat3.ResumeLayout(false);
            pnlStat3.PerformLayout();
            pnlStat4.ResumeLayout(false);
            pnlStat4.PerformLayout();
            mainTable.ResumeLayout(false);
            pnlForm.ResumeLayout(false);
            pnlForm.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numAge).EndInit();
            pnlGrid.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvRecords).EndInit();
            pnlGridActions.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlHeader;
        private Label lblHeaderTitle;
        private Label lblHeaderSubtitle;
        private Panel pnlSearchContainer;
        private TextBox txtSearch;
        private Label lblSearchIcon;
        private TableLayoutPanel pnlStats;
        private Panel pnlStat1;
        private Label lblStatValueTotal;
        private Label lblStatLabelTotal;
        private Panel pnlStat2;
        private Label lblStatValueStudents;
        private Label lblStatLabelStudents;
        private Panel pnlStat3;
        private Label lblStatValueStaff;
        private Label lblStatLabelStaff;
        private Panel pnlStat4;
        private Label lblStatValueAge;
        private Label lblStatLabelAge;
        private TableLayoutPanel mainTable;
        private Panel pnlForm;
        private Label lblFormTitle;
        private Label lblName;
        private TextBox txtName;
        private Label lblAge;
        private NumericUpDown numAge;
        private Label lblRole;
        private ComboBox cmbRole;
        private Button btnSave;
        private Button btnClear;
        private Label lblFormValidation;
        private Panel pnlGrid;
        private DataGridView dgvRecords;
        private FlowLayoutPanel pnlGridActions;
        private Button btnEdit;
        private Button btnDelete;
    }
}
