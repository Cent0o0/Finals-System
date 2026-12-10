using Guna.UI2.WinForms;

namespace Barangay_E_Service_System.USERCONTROLS.Resident
{
    partial class ResidentReservationControl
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

        #region Component Designer generated code

        private void InitializeComponent()
        {
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges1 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges2 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges3 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges4 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges5 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges6 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges7 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges8 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges9 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges10 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges11 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges12 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges13 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges14 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle7 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges15 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges16 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges17 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges18 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges19 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges20 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            pnlWelcome = new Panel();
            btnBackToDashboard = new Guna.UI2.WinForms.Guna2Button();
            lblWelcome = new Guna2HtmlLabel();
            pnlForm = new Panel();
            lblResident = new Label();
            lblEvent = new Label();
            lblEquipment = new Label();
            lblAdditional = new Label();
            lblFullName = new Label();
            txtFullName = new Guna2TextBox();
            lblAddress = new Label();
            txtAddress = new Guna2TextBox();
            lblContactNumber = new Label();
            txtContactNumber = new Guna2TextBox();
            lblEventName = new Label();
            txtEventName = new Guna2TextBox();
            lblEventLocation = new Label();
            txtEventLocation = new Guna2TextBox();
            lblBorrowingDate = new Label();
            dtpBorrowingDate = new Guna2DateTimePicker();
            lblReturnDate = new Label();
            dtpReturnDate = new Guna2DateTimePicker();
            dgvEquipment = new Guna2DataGridView();
            colEquipmentID = new DataGridViewTextBoxColumn();
            colEquipmentName = new DataGridViewTextBoxColumn();
            colAvailableQuantity = new DataGridViewTextBoxColumn();
            colAvailabilityStatus = new DataGridViewTextBoxColumn();
            colRequestedQuantity = new DataGridViewTextBoxColumn();
            lblRemarks = new Label();
            txtRemarks = new Guna2TextBox();
            btnBack = new Guna2Button();
            btnSubmit = new Guna2Button();
            lblRequestedTotal = new Label();
            lblBorrowingAgreement = new Label();
            chkAgreement = new Guna2CheckBox();
            flpEquipmentContainer = new FlowLayoutPanel();
            pnlWelcome.SuspendLayout();
            pnlForm.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvEquipment).BeginInit();
            SuspendLayout();
            // 
            // pnlWelcome
            // 
            pnlWelcome.BackColor = Color.FromArgb(234, 245, 245);
            pnlWelcome.Controls.Add(btnBackToDashboard);
            pnlWelcome.Controls.Add(lblWelcome);
            pnlWelcome.Dock = DockStyle.Top;
            pnlWelcome.Location = new Point(0, 0);
            pnlWelcome.Name = "pnlWelcome";
            pnlWelcome.Size = new Size(1000, 84);
            pnlWelcome.TabIndex = 0;
            //
            // btnBackToDashboard
            //
            btnBackToDashboard.AccessibleName = "Back to resident dashboard";
            btnBackToDashboard.BorderRadius = 6;
            btnBackToDashboard.BorderThickness = 0;
            btnBackToDashboard.Cursor = Cursors.Hand;
            btnBackToDashboard.FillColor = Color.FromArgb(234, 245, 245);
            btnBackToDashboard.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            btnBackToDashboard.ForeColor = Color.FromArgb(18, 52, 86);
            btnBackToDashboard.HoverState.FillColor = Color.Gainsboro;
            btnBackToDashboard.Location = new Point(20, 21);
            btnBackToDashboard.Name = "btnBackToDashboard";
            btnBackToDashboard.Size = new Size(42, 42);
            btnBackToDashboard.TabIndex = 1;
            btnBackToDashboard.Text = "<";
            btnBackToDashboard.Click += btnBack_Click;
            // 
            // lblWelcome
            // 
            lblWelcome.BackColor = Color.Transparent;
            lblWelcome.Font = new Font("Arial Rounded MT Bold", 20.25F);
            lblWelcome.ForeColor = Color.FromArgb(18, 52, 86);
            lblWelcome.Location = new Point(72, 25);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(260, 34);
            lblWelcome.TabIndex = 0;
            lblWelcome.Text = "Reserve Equipment";
            // 
            // pnlForm
            // 
            pnlForm.AutoScroll = true;
            pnlForm.AutoScrollMargin = new Size(0, 28);
            pnlForm.BackColor = Color.White;
            pnlForm.Controls.Add(lblResident);
            pnlForm.Controls.Add(lblEvent);
            pnlForm.Controls.Add(lblEquipment);
            pnlForm.Controls.Add(lblAdditional);
            pnlForm.Controls.Add(lblFullName);
            pnlForm.Controls.Add(txtFullName);
            pnlForm.Controls.Add(lblAddress);
            pnlForm.Controls.Add(txtAddress);
            pnlForm.Controls.Add(lblContactNumber);
            pnlForm.Controls.Add(txtContactNumber);
            pnlForm.Controls.Add(lblEventName);
            pnlForm.Controls.Add(txtEventName);
            pnlForm.Controls.Add(lblEventLocation);
            pnlForm.Controls.Add(txtEventLocation);
            pnlForm.Controls.Add(lblBorrowingDate);
            pnlForm.Controls.Add(dtpBorrowingDate);
            pnlForm.Controls.Add(lblReturnDate);
            pnlForm.Controls.Add(dtpReturnDate);
            pnlForm.Controls.Add(dgvEquipment);
            pnlForm.Controls.Add(lblRequestedTotal);
            pnlForm.Controls.Add(lblRemarks);
            pnlForm.Controls.Add(txtRemarks);
            pnlForm.Controls.Add(lblBorrowingAgreement);
            pnlForm.Controls.Add(chkAgreement);
            pnlForm.Controls.Add(btnBack);
            pnlForm.Controls.Add(btnSubmit);
            pnlForm.Dock = DockStyle.Fill;
            pnlForm.Location = new Point(0, 84);
            pnlForm.Name = "pnlForm";
            pnlForm.Size = new Size(1000, 677);
            pnlForm.TabIndex = 1;
            // 
            // lblResident
            // 
            lblResident.AutoSize = true;
            lblResident.Font = new Font("Arial Rounded MT Bold", 12F);
            lblResident.ForeColor = Color.FromArgb(18, 52, 86);
            lblResident.Location = new Point(34, 24);
            lblResident.Name = "lblResident";
            lblResident.Size = new Size(174, 18);
            lblResident.TabIndex = 0;
            lblResident.Text = "Resident Information";
            // 
            // lblEvent
            // 
            lblEvent.AutoSize = true;
            lblEvent.Font = new Font("Arial Rounded MT Bold", 12F);
            lblEvent.ForeColor = Color.FromArgb(18, 52, 86);
            lblEvent.Location = new Point(34, 233);
            lblEvent.Name = "lblEvent";
            lblEvent.Size = new Size(149, 18);
            lblEvent.TabIndex = 1;
            lblEvent.Text = "Event Information";
            // 
            // lblEquipment
            // 
            lblEquipment.AutoSize = true;
            lblEquipment.Font = new Font("Arial Rounded MT Bold", 12F);
            lblEquipment.ForeColor = Color.FromArgb(18, 52, 86);
            lblEquipment.Location = new Point(34, 442);
            lblEquipment.Name = "lblEquipment";
            lblEquipment.Size = new Size(172, 18);
            lblEquipment.TabIndex = 2;
            lblEquipment.Text = "Equipment Selection";
            // 
            // lblAdditional
            // 
            lblAdditional.AutoSize = true;
            lblAdditional.Font = new Font("Arial Rounded MT Bold", 12F);
            lblAdditional.ForeColor = Color.FromArgb(18, 52, 86);
            lblAdditional.Location = new Point(34, 688);
            lblAdditional.Name = "lblAdditional";
            lblAdditional.Size = new Size(183, 18);
            lblAdditional.TabIndex = 3;
            lblAdditional.Text = "Additional Information";
            // 
            // lblFullName
            // 
            lblFullName.AutoSize = true;
            lblFullName.Font = new Font("Arial Rounded MT Bold", 9.75F);
            lblFullName.ForeColor = Color.FromArgb(18, 52, 86);
            lblFullName.Location = new Point(34, 58);
            lblFullName.Name = "lblFullName";
            lblFullName.Size = new Size(72, 15);
            lblFullName.TabIndex = 4;
            lblFullName.Text = "Full Name";
            // 
            // txtFullName
            // 
            txtFullName.BorderColor = Color.Black;
            txtFullName.BorderRadius = 5;
            txtFullName.CustomizableEdges = customizableEdges1;
            txtFullName.DefaultText = "";
            txtFullName.FocusedState.BorderColor = Color.FromArgb(18, 52, 86);
            txtFullName.Font = new Font("Arial Rounded MT Bold", 10F);
            txtFullName.ForeColor = Color.Black;
            txtFullName.Location = new Point(34, 80);
            txtFullName.Name = "txtFullName";
            txtFullName.PlaceholderText = "";
            txtFullName.ReadOnly = true;
            txtFullName.SelectedText = "";
            txtFullName.ShadowDecoration.CustomizableEdges = customizableEdges2;
            txtFullName.Size = new Size(932, 34);
            txtFullName.TabIndex = 0;
            // 
            // lblAddress
            // 
            lblAddress.AutoSize = true;
            lblAddress.Font = new Font("Arial Rounded MT Bold", 9.75F);
            lblAddress.ForeColor = Color.FromArgb(18, 52, 86);
            lblAddress.Location = new Point(34, 137);
            lblAddress.Name = "lblAddress";
            lblAddress.Size = new Size(60, 15);
            lblAddress.TabIndex = 5;
            lblAddress.Text = "Address";
            // 
            // txtAddress
            // 
            txtAddress.BorderColor = Color.Black;
            txtAddress.BorderRadius = 5;
            txtAddress.CustomizableEdges = customizableEdges3;
            txtAddress.DefaultText = "";
            txtAddress.FocusedState.BorderColor = Color.FromArgb(18, 52, 86);
            txtAddress.Font = new Font("Arial Rounded MT Bold", 10F);
            txtAddress.ForeColor = Color.Black;
            txtAddress.Location = new Point(34, 159);
            txtAddress.Name = "txtAddress";
            txtAddress.PlaceholderText = "";
            txtAddress.ReadOnly = true;
            txtAddress.SelectedText = "";
            txtAddress.ShadowDecoration.CustomizableEdges = customizableEdges4;
            txtAddress.Size = new Size(614, 34);
            txtAddress.TabIndex = 1;
            // 
            // lblContactNumber
            // 
            lblContactNumber.AutoSize = true;
            lblContactNumber.Font = new Font("Arial Rounded MT Bold", 9.75F);
            lblContactNumber.ForeColor = Color.FromArgb(18, 52, 86);
            lblContactNumber.Location = new Point(672, 137);
            lblContactNumber.Name = "lblContactNumber";
            lblContactNumber.Size = new Size(114, 15);
            lblContactNumber.TabIndex = 6;
            lblContactNumber.Text = "Contact Number";
            // 
            // txtContactNumber
            // 
            txtContactNumber.BorderColor = Color.Black;
            txtContactNumber.BorderRadius = 5;
            txtContactNumber.CustomizableEdges = customizableEdges5;
            txtContactNumber.DefaultText = "";
            txtContactNumber.FocusedState.BorderColor = Color.FromArgb(18, 52, 86);
            txtContactNumber.Font = new Font("Arial Rounded MT Bold", 10F);
            txtContactNumber.ForeColor = Color.Black;
            txtContactNumber.Location = new Point(672, 159);
            txtContactNumber.Name = "txtContactNumber";
            txtContactNumber.PlaceholderText = "";
            txtContactNumber.ReadOnly = true;
            txtContactNumber.SelectedText = "";
            txtContactNumber.ShadowDecoration.CustomizableEdges = customizableEdges6;
            txtContactNumber.Size = new Size(294, 34);
            txtContactNumber.TabIndex = 2;
            // 
            // lblEventName
            // 
            lblEventName.AutoSize = true;
            lblEventName.Font = new Font("Arial Rounded MT Bold", 9.75F);
            lblEventName.ForeColor = Color.FromArgb(18, 52, 86);
            lblEventName.Location = new Point(34, 267);
            lblEventName.Name = "lblEventName";
            lblEventName.Size = new Size(149, 15);
            lblEventName.TabIndex = 7;
            lblEventName.Text = "Event Name / Purpose";
            // 
            // txtEventName
            // 
            txtEventName.BorderColor = Color.Black;
            txtEventName.BorderRadius = 5;
            txtEventName.CustomizableEdges = customizableEdges7;
            txtEventName.DefaultText = "";
            txtEventName.FocusedState.BorderColor = Color.FromArgb(18, 52, 86);
            txtEventName.Font = new Font("Arial Rounded MT Bold", 10F);
            txtEventName.ForeColor = Color.Black;
            txtEventName.Location = new Point(34, 289);
            txtEventName.MaxLength = 150;
            txtEventName.Name = "txtEventName";
            txtEventName.PlaceholderText = "";
            txtEventName.SelectedText = "";
            txtEventName.ShadowDecoration.CustomizableEdges = customizableEdges8;
            txtEventName.Size = new Size(450, 34);
            txtEventName.TabIndex = 3;
            // 
            // lblEventLocation
            // 
            lblEventLocation.AutoSize = true;
            lblEventLocation.Font = new Font("Arial Rounded MT Bold", 9.75F);
            lblEventLocation.ForeColor = Color.FromArgb(18, 52, 86);
            lblEventLocation.Location = new Point(516, 267);
            lblEventLocation.Name = "lblEventLocation";
            lblEventLocation.Size = new Size(104, 15);
            lblEventLocation.TabIndex = 8;
            lblEventLocation.Text = "Event Location";
            // 
            // txtEventLocation
            // 
            txtEventLocation.BorderColor = Color.Black;
            txtEventLocation.BorderRadius = 5;
            txtEventLocation.CustomizableEdges = customizableEdges9;
            txtEventLocation.DefaultText = "";
            txtEventLocation.FocusedState.BorderColor = Color.FromArgb(18, 52, 86);
            txtEventLocation.Font = new Font("Arial Rounded MT Bold", 10F);
            txtEventLocation.ForeColor = Color.Black;
            txtEventLocation.Location = new Point(516, 289);
            txtEventLocation.MaxLength = 255;
            txtEventLocation.Name = "txtEventLocation";
            txtEventLocation.PlaceholderText = "";
            txtEventLocation.SelectedText = "";
            txtEventLocation.ShadowDecoration.CustomizableEdges = customizableEdges10;
            txtEventLocation.Size = new Size(450, 34);
            txtEventLocation.TabIndex = 4;
            // 
            // lblBorrowingDate
            // 
            lblBorrowingDate.AutoSize = true;
            lblBorrowingDate.Font = new Font("Arial Rounded MT Bold", 9.75F);
            lblBorrowingDate.ForeColor = Color.FromArgb(18, 52, 86);
            lblBorrowingDate.Location = new Point(34, 346);
            lblBorrowingDate.Name = "lblBorrowingDate";
            lblBorrowingDate.Size = new Size(109, 15);
            lblBorrowingDate.TabIndex = 9;
            lblBorrowingDate.Text = "Borrowing Date";
            // 
            // dtpBorrowingDate
            // 
            dtpBorrowingDate.BorderRadius = 5;
            dtpBorrowingDate.BorderThickness = 1;
            dtpBorrowingDate.Checked = true;
            dtpBorrowingDate.CustomizableEdges = customizableEdges11;
            dtpBorrowingDate.FillColor = Color.White;
            dtpBorrowingDate.Font = new Font("Arial Rounded MT Bold", 10F);
            dtpBorrowingDate.ForeColor = Color.Black;
            dtpBorrowingDate.Format = DateTimePickerFormat.Short;
            dtpBorrowingDate.Location = new Point(34, 368);
            dtpBorrowingDate.MaxDate = new DateTime(9998, 12, 31, 0, 0, 0, 0);
            dtpBorrowingDate.MinDate = new DateTime(1753, 1, 1, 0, 0, 0, 0);
            dtpBorrowingDate.Name = "dtpBorrowingDate";
            dtpBorrowingDate.ShadowDecoration.CustomizableEdges = customizableEdges12;
            dtpBorrowingDate.Size = new Size(450, 36);
            dtpBorrowingDate.TabIndex = 5;
            dtpBorrowingDate.Value = new DateTime(2026, 12, 7, 19, 35, 46, 581);
            dtpBorrowingDate.ValueChanged += dtpBorrowingDate_ValueChanged;
            // 
            // lblReturnDate
            // 
            lblReturnDate.AutoSize = true;
            lblReturnDate.Font = new Font("Arial Rounded MT Bold", 9.75F);
            lblReturnDate.ForeColor = Color.FromArgb(18, 52, 86);
            lblReturnDate.Location = new Point(516, 346);
            lblReturnDate.Name = "lblReturnDate";
            lblReturnDate.Size = new Size(85, 15);
            lblReturnDate.TabIndex = 10;
            lblReturnDate.Text = "Return Date";
            // 
            // dtpReturnDate
            // 
            dtpReturnDate.BorderRadius = 5;
            dtpReturnDate.BorderThickness = 1;
            dtpReturnDate.Checked = true;
            dtpReturnDate.CustomizableEdges = customizableEdges13;
            dtpReturnDate.FillColor = Color.White;
            dtpReturnDate.Font = new Font("Arial Rounded MT Bold", 10F);
            dtpReturnDate.ForeColor = Color.Black;
            dtpReturnDate.Format = DateTimePickerFormat.Short;
            dtpReturnDate.Location = new Point(516, 368);
            dtpReturnDate.MaxDate = new DateTime(9998, 12, 31, 0, 0, 0, 0);
            dtpReturnDate.MinDate = new DateTime(1753, 1, 1, 0, 0, 0, 0);
            dtpReturnDate.Name = "dtpReturnDate";
            dtpReturnDate.ShadowDecoration.CustomizableEdges = customizableEdges14;
            dtpReturnDate.Size = new Size(450, 36);
            dtpReturnDate.TabIndex = 6;
            dtpReturnDate.Value = new DateTime(2026, 12, 7, 19, 35, 46, 648);
            dtpReturnDate.ValueChanged += dtpReturnDate_ValueChanged;
            // 
            // dgvEquipment
            // 
            dgvEquipment.AllowUserToAddRows = false;
            dgvEquipment.AllowUserToDeleteRows = false;
            dgvEquipment.AllowUserToResizeColumns = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(240, 245, 250);
            dgvEquipment.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvEquipment.BackgroundColor = Color.Gainsboro;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(18, 52, 86);
            dataGridViewCellStyle2.Font = new Font("Arial Rounded MT Bold", 12F);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvEquipment.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvEquipment.ColumnHeadersHeight = 34;
            dgvEquipment.Columns.AddRange(new DataGridViewColumn[] { colEquipmentID, colEquipmentName, colAvailableQuantity, colAvailabilityStatus, colRequestedQuantity });
            dataGridViewCellStyle7.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle7.BackColor = Color.White;
            dataGridViewCellStyle7.Font = new Font("Arial Rounded MT Bold", 10F);
            dataGridViewCellStyle7.ForeColor = Color.FromArgb(18, 52, 86);
            dataGridViewCellStyle7.SelectionBackColor = Color.FromArgb(201, 221, 240);
            dataGridViewCellStyle7.SelectionForeColor = Color.FromArgb(18, 52, 86);
            dataGridViewCellStyle7.WrapMode = DataGridViewTriState.False;
            dgvEquipment.DefaultCellStyle = dataGridViewCellStyle7;
            dgvEquipment.EditMode = DataGridViewEditMode.EditOnEnter;
            dgvEquipment.GridColor = Color.FromArgb(223, 231, 239);
            dgvEquipment.Location = new Point(34, 476);
            dgvEquipment.MultiSelect = false;
            dgvEquipment.Name = "dgvEquipment";
            dgvEquipment.RowHeadersVisible = false;
            dgvEquipment.RowTemplate.Height = 30;
            dgvEquipment.SelectionMode = DataGridViewSelectionMode.CellSelect;
            dgvEquipment.Size = new Size(932, 160);
            dgvEquipment.TabIndex = 7;
            dgvEquipment.ThemeStyle.AlternatingRowsStyle.BackColor = Color.FromArgb(240, 245, 250);
            dgvEquipment.ThemeStyle.BackColor = Color.Gainsboro;
            dgvEquipment.ThemeStyle.GridColor = Color.FromArgb(223, 231, 239);
            dgvEquipment.ThemeStyle.HeaderStyle.BackColor = Color.FromArgb(18, 52, 86);
            dgvEquipment.ThemeStyle.HeaderStyle.Font = new Font("Arial Rounded MT Bold", 12F);
            dgvEquipment.ThemeStyle.HeaderStyle.HeaightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvEquipment.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvEquipment.ThemeStyle.HeaderStyle.Height = 34;
            dgvEquipment.ThemeStyle.RowsStyle.Font = new Font("Arial Rounded MT Bold", 10F);
            dgvEquipment.ThemeStyle.RowsStyle.ForeColor = Color.FromArgb(18, 52, 86);
            dgvEquipment.ThemeStyle.RowsStyle.Height = 30;
            dgvEquipment.ThemeStyle.RowsStyle.SelectionBackColor = Color.FromArgb(201, 221, 240);
            dgvEquipment.ThemeStyle.RowsStyle.SelectionForeColor = Color.FromArgb(18, 52, 86);
            dgvEquipment.CellValidating += dgvEquipment_CellValidating;
            dgvEquipment.CellEndEdit += dgvEquipment_CellEndEdit;
            dgvEquipment.CellValueChanged += dgvEquipment_CellValueChanged;
            // 
            // colEquipmentID
            // 
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            colEquipmentID.DefaultCellStyle = dataGridViewCellStyle3;
            colEquipmentID.HeaderText = "Equipment ID";
            colEquipmentID.Name = "colEquipmentID";
            colEquipmentID.ReadOnly = true;
            colEquipmentID.Resizable = DataGridViewTriState.False;
            colEquipmentID.Visible = false;
            // 
            // colEquipmentName
            // 
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
            colEquipmentName.DefaultCellStyle = dataGridViewCellStyle4;
            colEquipmentName.FillWeight = 35F;
            colEquipmentName.HeaderText = "Equipment Name";
            colEquipmentName.MinimumWidth = 155;
            colEquipmentName.Name = "colEquipmentName";
            colEquipmentName.ReadOnly = true;
            colEquipmentName.Resizable = DataGridViewTriState.False;
            colEquipmentName.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colAvailableQuantity
            // 
            dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colAvailableQuantity.DefaultCellStyle = dataGridViewCellStyle5;
            colAvailableQuantity.FillWeight = 22F;
            colAvailableQuantity.HeaderText = "Available Quantity";
            colAvailableQuantity.MinimumWidth = 166;
            colAvailableQuantity.Name = "colAvailableQuantity";
            colAvailableQuantity.ReadOnly = true;
            colAvailableQuantity.Resizable = DataGridViewTriState.False;
            colAvailableQuantity.SortMode = DataGridViewColumnSortMode.NotSortable;
            //
            // colAvailabilityStatus
            //
            colAvailabilityStatus.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colAvailabilityStatus.FillWeight = 20F;
            colAvailabilityStatus.HeaderText = "Availability Status";
            colAvailabilityStatus.MinimumWidth = 165;
            colAvailabilityStatus.Name = "colAvailabilityStatus";
            colAvailabilityStatus.ReadOnly = true;
            colAvailabilityStatus.Resizable = DataGridViewTriState.False;
            colAvailabilityStatus.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colRequestedQuantity
            // 
            dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle6.BackColor = Color.LightYellow;
            colRequestedQuantity.DefaultCellStyle = dataGridViewCellStyle6;
            colRequestedQuantity.FillWeight = 23F;
            colRequestedQuantity.HeaderText = "Requested Quantity";
            colRequestedQuantity.MinimumWidth = 175;
            colRequestedQuantity.Name = "colRequestedQuantity";
            colRequestedQuantity.MaxInputLength = 10;
            colRequestedQuantity.Resizable = DataGridViewTriState.False;
            colRequestedQuantity.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // lblRemarks
            // 
            lblRemarks.AutoSize = true;
            lblRemarks.Font = new Font("Arial Rounded MT Bold", 9.75F);
            lblRemarks.ForeColor = Color.FromArgb(18, 52, 86);
            lblRemarks.Location = new Point(34, 722);
            lblRemarks.Name = "lblRemarks";
            lblRemarks.Size = new Size(201, 15);
            lblRemarks.TabIndex = 11;
            lblRemarks.Text = "Additional Remarks (Optional)";
            // 
            // txtRemarks
            // 
            txtRemarks.BorderColor = Color.Black;
            txtRemarks.BorderRadius = 5;
            txtRemarks.CustomizableEdges = customizableEdges15;
            txtRemarks.DefaultText = "";
            txtRemarks.FocusedState.BorderColor = Color.FromArgb(18, 52, 86);
            txtRemarks.Font = new Font("Arial Rounded MT Bold", 10F);
            txtRemarks.ForeColor = Color.Black;
            txtRemarks.Location = new Point(34, 744);
            txtRemarks.Multiline = true;
            txtRemarks.MaxLength = 1000;
            txtRemarks.Name = "txtRemarks";
            txtRemarks.PlaceholderText = "";
            txtRemarks.SelectedText = "";
            txtRemarks.ShadowDecoration.CustomizableEdges = customizableEdges16;
            txtRemarks.Size = new Size(932, 80);
            txtRemarks.TabIndex = 8;
            // 
            // btnBack
            // 
            btnBack.BorderColor = Color.FromArgb(18, 52, 86);
            btnBack.BorderRadius = 5;
            btnBack.BorderThickness = 1;
            btnBack.CustomizableEdges = customizableEdges17;
            btnBack.FillColor = Color.White;
            btnBack.Font = new Font("Arial Rounded MT Bold", 9.75F);
            btnBack.ForeColor = Color.FromArgb(18, 52, 86);
            btnBack.Location = new Point(34, 933);
            btnBack.Name = "btnBack";
            btnBack.ShadowDecoration.CustomizableEdges = customizableEdges18;
            btnBack.Size = new Size(128, 42);
            btnBack.CausesValidation = false;
            btnBack.TabIndex = 11;
            btnBack.Text = "Back";
            btnBack.Click += btnBack_Click;
            // 
            // btnSubmit
            // 
            btnSubmit.BorderColor = Color.FromArgb(18, 52, 86);
            btnSubmit.BorderRadius = 5;
            btnSubmit.BorderThickness = 1;
            btnSubmit.CustomizableEdges = customizableEdges19;
            btnSubmit.DisabledState.FillColor = Color.FromArgb(226, 232, 240);
            btnSubmit.DisabledState.ForeColor = Color.FromArgb(71, 85, 105);
            btnSubmit.Enabled = false;
            btnSubmit.FillColor = Color.FromArgb(18, 52, 86);
            btnSubmit.Font = new Font("Arial Rounded MT Bold", 9.75F);
            btnSubmit.ForeColor = Color.White;
            btnSubmit.Location = new Point(776, 933);
            btnSubmit.Name = "btnSubmit";
            btnSubmit.ShadowDecoration.CustomizableEdges = customizableEdges20;
            btnSubmit.Size = new Size(190, 42);
            btnSubmit.TabIndex = 10;
            btnSubmit.Text = "Submit Reservation";
            btnSubmit.Click += btnSubmit_Click_1;
            //
            // lblRequestedTotal
            //
            lblRequestedTotal.Font = new Font("Arial Rounded MT Bold", 10F);
            lblRequestedTotal.ForeColor = Color.FromArgb(18, 52, 86);
            lblRequestedTotal.Location = new Point(34, 644);
            lblRequestedTotal.Name = "lblRequestedTotal";
            lblRequestedTotal.Size = new Size(932, 22);
            lblRequestedTotal.Text = "Total Requested Quantity: 0";
            lblRequestedTotal.TextAlign = ContentAlignment.MiddleRight;
            //
            // lblBorrowingAgreement
            //
            lblBorrowingAgreement.Font = new Font("Arial Rounded MT Bold", 10F);
            lblBorrowingAgreement.ForeColor = Color.FromArgb(18, 52, 86);
            lblBorrowingAgreement.Location = new Point(34, 846);
            lblBorrowingAgreement.Name = "lblBorrowingAgreement";
            lblBorrowingAgreement.Size = new Size(932, 46);
            lblBorrowingAgreement.Text = "I agree to return all borrowed equipment on the scheduled return date and in good condition. " +
                "I understand that any loss or damage may require repair, replacement, or compensation, subject to barangay policies.";
            //
            // chkAgreement
            //
            chkAgreement.AccessibleDescription = lblBorrowingAgreement.Text;
            chkAgreement.AutoSize = true;
            chkAgreement.CheckedState.BorderColor = Color.FromArgb(18, 52, 86);
            chkAgreement.CheckedState.FillColor = Color.FromArgb(18, 52, 86);
            chkAgreement.Font = new Font("Arial Rounded MT Bold", 10F);
            chkAgreement.ForeColor = Color.FromArgb(18, 52, 86);
            chkAgreement.Location = new Point(34, 896);
            chkAgreement.Name = "chkAgreement";
            chkAgreement.TabIndex = 9;
            chkAgreement.Text = "I acknowledge the borrowing agreement.";
            chkAgreement.UncheckedState.BorderColor = Color.FromArgb(125, 137, 149);
            chkAgreement.UncheckedState.BorderThickness = 1;
            chkAgreement.UncheckedState.FillColor = Color.White;
            chkAgreement.CheckedChanged += chkAgreement_CheckedChanged;
            // 
            // flpEquipmentContainer
            // 
            flpEquipmentContainer.Location = new Point(0, 0);
            flpEquipmentContainer.Name = "flpEquipmentContainer";
            flpEquipmentContainer.Size = new Size(200, 100);
            flpEquipmentContainer.TabIndex = 2;
            flpEquipmentContainer.Visible = false;
            // 
            // ResidentReservationControl
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.White;
            Controls.Add(pnlForm);
            Controls.Add(pnlWelcome);
            Controls.Add(flpEquipmentContainer);
            Name = "ResidentReservationControl";
            Size = new Size(1000, 761);
            pnlWelcome.ResumeLayout(false);
            pnlWelcome.PerformLayout();
            pnlForm.ResumeLayout(false);
            pnlForm.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvEquipment).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlWelcome;
        private Guna.UI2.WinForms.Guna2Button btnBackToDashboard;
        private Guna2HtmlLabel lblWelcome;
        private Panel pnlForm;
        private Label lblResident;
        private Label lblEvent;
        private Label lblEquipment;
        private Label lblAdditional;
        private Label lblFullName;
        private Guna2TextBox txtFullName;
        private Label lblAddress;
        private Guna2TextBox txtAddress;
        private Label lblContactNumber;
        private Guna2TextBox txtContactNumber;
        private Label lblEventName;
        private Guna2TextBox txtEventName;
        private Label lblEventLocation;
        private Guna2TextBox txtEventLocation;
        private Label lblBorrowingDate;
        private Guna2DateTimePicker dtpBorrowingDate;
        private Label lblReturnDate;
        private Guna2DateTimePicker dtpReturnDate;
        private Guna2DataGridView dgvEquipment;
        private Label lblRemarks;
        private Guna2TextBox txtRemarks;
        private Guna2Button btnBack;
        private Guna2Button btnSubmit;
        private Label lblRequestedTotal;
        private Label lblBorrowingAgreement;
        private Guna2CheckBox chkAgreement;
        private FlowLayoutPanel flpEquipmentContainer;
        private DataGridViewTextBoxColumn colEquipmentID;
        private DataGridViewTextBoxColumn colEquipmentName;
        private DataGridViewTextBoxColumn colAvailableQuantity;
        private DataGridViewTextBoxColumn colAvailabilityStatus;
        private DataGridViewTextBoxColumn colRequestedQuantity;
    }
}
