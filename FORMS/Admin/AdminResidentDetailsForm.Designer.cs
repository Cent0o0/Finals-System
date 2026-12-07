using System.Drawing;
using System.Windows.Forms;
using Guna.UI2.WinForms;

namespace Barangay_E_Service_System.FORMS.Admin
{
    partial class AdminResidentDetailsForm
    {
        private void InitializeComponent()
        {
            Color primaryColor = Color.FromArgb(18, 52, 86);
            Color sectionColor = Color.FromArgb(234, 245, 245);
            Font valueFont = new Font("Arial Rounded MT Bold", 10F, FontStyle.Regular);
            Font sectionFont = new Font("Arial Rounded MT Bold", 12F, FontStyle.Regular);

            pnlHeader = new Panel();
            lblTitle = new Guna2HtmlLabel();
            pnlContent = new Panel();
            tlpSections = new TableLayoutPanel();
            lblPersonalInformation = new Label();
            tlpPersonalInformation = new TableLayoutPanel();
            lblResidentID = new Label();
            lblResidentIDValue = new Label();
            lblFullName = new Label();
            lblFullNameValue = new Label();
            lblDateOfBirth = new Label();
            lblDateOfBirthValue = new Label();
            lblAge = new Label();
            lblAgeValue = new Label();
            lblSex = new Label();
            lblSexValue = new Label();
            lblCivilStatus = new Label();
            lblCivilStatusValue = new Label();
            lblCitizenship = new Label();
            lblCitizenshipValue = new Label();
            lblOccupation = new Label();
            lblOccupationValue = new Label();
            lblResidencyInformation = new Label();
            tlpResidencyInformation = new TableLayoutPanel();
            lblEmail = new Label();
            lblEmailValue = new Label();
            lblContactNumber = new Label();
            lblContactNumberValue = new Label();
            lblCompleteAddress = new Label();
            lblCompleteAddressValue = new Label();
            lblPurok = new Label();
            lblPurokValue = new Label();
            lblResidencyStart = new Label();
            lblResidencyStartValue = new Label();
            lblAccountInformation = new Label();
            tlpAccountInformation = new TableLayoutPanel();
            lblRegistrationDate = new Label();
            lblRegistrationDateValue = new Label();
            lblProfileCompletionStatus = new Label();
            lblProfileCompletionStatusValue = new Label();
            lblAccountStatus = new Label();
            lblAccountStatusValue = new Label();
            pnlFooter = new Panel();
            btnToggleAccount = new Guna2Button();
            btnClose = new Guna2Button();

            pnlHeader.SuspendLayout();
            pnlContent.SuspendLayout();
            tlpSections.SuspendLayout();
            tlpPersonalInformation.SuspendLayout();
            tlpResidencyInformation.SuspendLayout();
            tlpAccountInformation.SuspendLayout();
            pnlFooter.SuspendLayout();
            SuspendLayout();

            pnlHeader.BackColor = sectionColor;
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(834, 84);

            lblTitle.BackColor = Color.Transparent;
            lblTitle.Font = new Font("Arial Rounded MT Bold", 20.25F, FontStyle.Regular);
            lblTitle.ForeColor = primaryColor;
            lblTitle.Location = new Point(28, 24);
            lblTitle.Name = "lblTitle";
            lblTitle.Text = "Resident Details";

            pnlHeader.Controls.Add(lblTitle);

            pnlContent.AutoScroll = true;
            pnlContent.AutoScrollMargin = new Size(0, 16);
            pnlContent.Dock = DockStyle.Fill;
            pnlContent.Name = "pnlContent";
            pnlContent.Padding = new Padding(28, 20, 28, 0);
            pnlContent.Size = new Size(834, 461);
            pnlContent.TabIndex = 0;

            tlpSections.AutoSize = true;
            tlpSections.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tlpSections.ColumnCount = 1;
            tlpSections.Dock = DockStyle.Top;
            tlpSections.GrowStyle = TableLayoutPanelGrowStyle.FixedSize;
            tlpSections.Margin = Padding.Empty;
            tlpSections.Name = "tlpSections";
            tlpSections.RowCount = 6;

            tlpSections.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));

            lblPersonalInformation.BackColor = sectionColor;
            lblPersonalInformation.Dock = DockStyle.Top;
            lblPersonalInformation.Font = sectionFont;
            lblPersonalInformation.ForeColor = primaryColor;
            lblPersonalInformation.Height = 32;
            lblPersonalInformation.Margin = Padding.Empty;
            lblPersonalInformation.Name = "lblPersonalInformation";
            lblPersonalInformation.Padding = new Padding(10, 0, 0, 0);
            lblPersonalInformation.Text = "Personal Information";
            lblPersonalInformation.TextAlign = ContentAlignment.MiddleLeft;

            tlpPersonalInformation.AutoSize = true;
            tlpPersonalInformation.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tlpPersonalInformation.ColumnCount = 2;
            tlpPersonalInformation.Dock = DockStyle.Top;
            tlpPersonalInformation.Font = new Font("Arial Rounded MT Bold", 10F);
            tlpPersonalInformation.ForeColor = primaryColor;
            tlpPersonalInformation.Margin = new Padding(0, 4, 0, 16);
            tlpPersonalInformation.Name = "tlpPersonalInformation";
            tlpPersonalInformation.RowCount = 8;
            tlpPersonalInformation.TabIndex = 0;

            tlpPersonalInformation.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35F));
            tlpPersonalInformation.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65F));
            tlpPersonalInformation.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpPersonalInformation.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpPersonalInformation.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpPersonalInformation.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpPersonalInformation.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpPersonalInformation.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpPersonalInformation.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpPersonalInformation.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            lblResidentID.AutoSize = true;
            lblResidentID.Dock = DockStyle.Fill;
            lblResidentID.Margin = new Padding(10, 0, 10, 0);
            lblResidentID.MinimumSize = new Size(0, 28);
            lblResidentID.Name = "lblResidentID";
            lblResidentID.Text = "Resident ID";
            lblResidentID.TextAlign = ContentAlignment.MiddleLeft;

            lblResidentIDValue.AutoSize = true;
            lblResidentIDValue.Dock = DockStyle.Fill;
            lblResidentIDValue.Font = valueFont;
            lblResidentIDValue.Margin = new Padding(0, 0, 10, 0);
            lblResidentIDValue.MinimumSize = new Size(0, 28);
            lblResidentIDValue.Name = "lblResidentIDValue";
            lblResidentIDValue.TextAlign = ContentAlignment.MiddleLeft;
            lblResidentIDValue.UseMnemonic = false;

            lblFullName.AutoSize = true;
            lblFullName.Dock = DockStyle.Fill;
            lblFullName.Margin = new Padding(10, 0, 10, 0);
            lblFullName.MinimumSize = new Size(0, 28);
            lblFullName.Name = "lblFullName";
            lblFullName.Text = "Full Name";
            lblFullName.TextAlign = ContentAlignment.MiddleLeft;

            lblFullNameValue.AutoSize = true;
            lblFullNameValue.Dock = DockStyle.Fill;
            lblFullNameValue.Font = valueFont;
            lblFullNameValue.Margin = new Padding(0, 0, 10, 0);
            lblFullNameValue.MinimumSize = new Size(0, 28);
            lblFullNameValue.Name = "lblFullNameValue";
            lblFullNameValue.TextAlign = ContentAlignment.MiddleLeft;
            lblFullNameValue.UseMnemonic = false;

            lblDateOfBirth.AutoSize = true;
            lblDateOfBirth.Dock = DockStyle.Fill;
            lblDateOfBirth.Margin = new Padding(10, 0, 10, 0);
            lblDateOfBirth.MinimumSize = new Size(0, 28);
            lblDateOfBirth.Name = "lblDateOfBirth";
            lblDateOfBirth.Text = "Date of Birth";
            lblDateOfBirth.TextAlign = ContentAlignment.MiddleLeft;

            lblDateOfBirthValue.AutoSize = true;
            lblDateOfBirthValue.Dock = DockStyle.Fill;
            lblDateOfBirthValue.Font = valueFont;
            lblDateOfBirthValue.Margin = new Padding(0, 0, 10, 0);
            lblDateOfBirthValue.MinimumSize = new Size(0, 28);
            lblDateOfBirthValue.Name = "lblDateOfBirthValue";
            lblDateOfBirthValue.TextAlign = ContentAlignment.MiddleLeft;
            lblDateOfBirthValue.UseMnemonic = false;

            lblAge.AutoSize = true;
            lblAge.Dock = DockStyle.Fill;
            lblAge.Margin = new Padding(10, 0, 10, 0);
            lblAge.MinimumSize = new Size(0, 28);
            lblAge.Name = "lblAge";
            lblAge.Text = "Age";
            lblAge.TextAlign = ContentAlignment.MiddleLeft;

            lblAgeValue.AutoSize = true;
            lblAgeValue.Dock = DockStyle.Fill;
            lblAgeValue.Font = valueFont;
            lblAgeValue.Margin = new Padding(0, 0, 10, 0);
            lblAgeValue.MinimumSize = new Size(0, 28);
            lblAgeValue.Name = "lblAgeValue";
            lblAgeValue.TextAlign = ContentAlignment.MiddleLeft;
            lblAgeValue.UseMnemonic = false;

            lblSex.AutoSize = true;
            lblSex.Dock = DockStyle.Fill;
            lblSex.Margin = new Padding(10, 0, 10, 0);
            lblSex.MinimumSize = new Size(0, 28);
            lblSex.Name = "lblSex";
            lblSex.Text = "Sex";
            lblSex.TextAlign = ContentAlignment.MiddleLeft;

            lblSexValue.AutoSize = true;
            lblSexValue.Dock = DockStyle.Fill;
            lblSexValue.Font = valueFont;
            lblSexValue.Margin = new Padding(0, 0, 10, 0);
            lblSexValue.MinimumSize = new Size(0, 28);
            lblSexValue.Name = "lblSexValue";
            lblSexValue.TextAlign = ContentAlignment.MiddleLeft;
            lblSexValue.UseMnemonic = false;

            lblCivilStatus.AutoSize = true;
            lblCivilStatus.Dock = DockStyle.Fill;
            lblCivilStatus.Margin = new Padding(10, 0, 10, 0);
            lblCivilStatus.MinimumSize = new Size(0, 28);
            lblCivilStatus.Name = "lblCivilStatus";
            lblCivilStatus.Text = "Civil Status";
            lblCivilStatus.TextAlign = ContentAlignment.MiddleLeft;

            lblCivilStatusValue.AutoSize = true;
            lblCivilStatusValue.Dock = DockStyle.Fill;
            lblCivilStatusValue.Font = valueFont;
            lblCivilStatusValue.Margin = new Padding(0, 0, 10, 0);
            lblCivilStatusValue.MinimumSize = new Size(0, 28);
            lblCivilStatusValue.Name = "lblCivilStatusValue";
            lblCivilStatusValue.TextAlign = ContentAlignment.MiddleLeft;
            lblCivilStatusValue.UseMnemonic = false;

            lblCitizenship.AutoSize = true;
            lblCitizenship.Dock = DockStyle.Fill;
            lblCitizenship.Margin = new Padding(10, 0, 10, 0);
            lblCitizenship.MinimumSize = new Size(0, 28);
            lblCitizenship.Name = "lblCitizenship";
            lblCitizenship.Text = "Citizenship";
            lblCitizenship.TextAlign = ContentAlignment.MiddleLeft;

            lblCitizenshipValue.AutoSize = true;
            lblCitizenshipValue.Dock = DockStyle.Fill;
            lblCitizenshipValue.Font = valueFont;
            lblCitizenshipValue.Margin = new Padding(0, 0, 10, 0);
            lblCitizenshipValue.MinimumSize = new Size(0, 28);
            lblCitizenshipValue.Name = "lblCitizenshipValue";
            lblCitizenshipValue.TextAlign = ContentAlignment.MiddleLeft;
            lblCitizenshipValue.UseMnemonic = false;

            lblOccupation.AutoSize = true;
            lblOccupation.Dock = DockStyle.Fill;
            lblOccupation.Margin = new Padding(10, 0, 10, 0);
            lblOccupation.MinimumSize = new Size(0, 28);
            lblOccupation.Name = "lblOccupation";
            lblOccupation.Text = "Occupation";
            lblOccupation.TextAlign = ContentAlignment.MiddleLeft;

            lblOccupationValue.AutoSize = true;
            lblOccupationValue.Dock = DockStyle.Fill;
            lblOccupationValue.Font = valueFont;
            lblOccupationValue.Margin = new Padding(0, 0, 10, 0);
            lblOccupationValue.MinimumSize = new Size(0, 28);
            lblOccupationValue.Name = "lblOccupationValue";
            lblOccupationValue.TextAlign = ContentAlignment.MiddleLeft;
            lblOccupationValue.UseMnemonic = false;

            tlpPersonalInformation.Controls.Add(lblResidentID, 0, 0);
            tlpPersonalInformation.Controls.Add(lblResidentIDValue, 1, 0);
            tlpPersonalInformation.Controls.Add(lblFullName, 0, 1);
            tlpPersonalInformation.Controls.Add(lblFullNameValue, 1, 1);
            tlpPersonalInformation.Controls.Add(lblDateOfBirth, 0, 2);
            tlpPersonalInformation.Controls.Add(lblDateOfBirthValue, 1, 2);
            tlpPersonalInformation.Controls.Add(lblAge, 0, 3);
            tlpPersonalInformation.Controls.Add(lblAgeValue, 1, 3);
            tlpPersonalInformation.Controls.Add(lblSex, 0, 4);
            tlpPersonalInformation.Controls.Add(lblSexValue, 1, 4);
            tlpPersonalInformation.Controls.Add(lblCivilStatus, 0, 5);
            tlpPersonalInformation.Controls.Add(lblCivilStatusValue, 1, 5);
            tlpPersonalInformation.Controls.Add(lblCitizenship, 0, 6);
            tlpPersonalInformation.Controls.Add(lblCitizenshipValue, 1, 6);
            tlpPersonalInformation.Controls.Add(lblOccupation, 0, 7);
            tlpPersonalInformation.Controls.Add(lblOccupationValue, 1, 7);

            lblResidencyInformation.BackColor = sectionColor;
            lblResidencyInformation.Dock = DockStyle.Top;
            lblResidencyInformation.Font = sectionFont;
            lblResidencyInformation.ForeColor = primaryColor;
            lblResidencyInformation.Height = 32;
            lblResidencyInformation.Margin = Padding.Empty;
            lblResidencyInformation.Name = "lblResidencyInformation";
            lblResidencyInformation.Padding = new Padding(10, 0, 0, 0);
            lblResidencyInformation.Text = "Contact and Residency Information";
            lblResidencyInformation.TextAlign = ContentAlignment.MiddleLeft;

            tlpResidencyInformation.AutoSize = true;
            tlpResidencyInformation.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tlpResidencyInformation.ColumnCount = 2;
            tlpResidencyInformation.Dock = DockStyle.Top;
            tlpResidencyInformation.Font = new Font("Arial Rounded MT Bold", 10F);
            tlpResidencyInformation.ForeColor = primaryColor;
            tlpResidencyInformation.Margin = new Padding(0, 4, 0, 16);
            tlpResidencyInformation.Name = "tlpResidencyInformation";
            tlpResidencyInformation.RowCount = 5;
            tlpResidencyInformation.TabIndex = 1;

            tlpResidencyInformation.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35F));
            tlpResidencyInformation.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65F));
            tlpResidencyInformation.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpResidencyInformation.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpResidencyInformation.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpResidencyInformation.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpResidencyInformation.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            lblEmail.AutoSize = true;
            lblEmail.Dock = DockStyle.Fill;
            lblEmail.Margin = new Padding(10, 0, 10, 0);
            lblEmail.MinimumSize = new Size(0, 28);
            lblEmail.Name = "lblEmail";
            lblEmail.Text = "Email";
            lblEmail.TextAlign = ContentAlignment.MiddleLeft;

            lblEmailValue.AutoSize = true;
            lblEmailValue.Dock = DockStyle.Fill;
            lblEmailValue.Font = valueFont;
            lblEmailValue.Margin = new Padding(0, 0, 10, 0);
            lblEmailValue.MinimumSize = new Size(0, 28);
            lblEmailValue.Name = "lblEmailValue";
            lblEmailValue.TextAlign = ContentAlignment.MiddleLeft;
            lblEmailValue.UseMnemonic = false;

            lblContactNumber.AutoSize = true;
            lblContactNumber.Dock = DockStyle.Fill;
            lblContactNumber.Margin = new Padding(10, 0, 10, 0);
            lblContactNumber.MinimumSize = new Size(0, 28);
            lblContactNumber.Name = "lblContactNumber";
            lblContactNumber.Text = "Contact Number";
            lblContactNumber.TextAlign = ContentAlignment.MiddleLeft;

            lblContactNumberValue.AutoSize = true;
            lblContactNumberValue.Dock = DockStyle.Fill;
            lblContactNumberValue.Font = valueFont;
            lblContactNumberValue.Margin = new Padding(0, 0, 10, 0);
            lblContactNumberValue.MinimumSize = new Size(0, 28);
            lblContactNumberValue.Name = "lblContactNumberValue";
            lblContactNumberValue.TextAlign = ContentAlignment.MiddleLeft;
            lblContactNumberValue.UseMnemonic = false;

            lblCompleteAddress.AutoSize = true;
            lblCompleteAddress.Dock = DockStyle.Fill;
            lblCompleteAddress.Margin = new Padding(10, 0, 10, 0);
            lblCompleteAddress.MinimumSize = new Size(0, 28);
            lblCompleteAddress.Name = "lblCompleteAddress";
            lblCompleteAddress.Text = "Complete Address";
            lblCompleteAddress.TextAlign = ContentAlignment.MiddleLeft;

            lblCompleteAddressValue.AutoSize = true;
            lblCompleteAddressValue.Dock = DockStyle.Fill;
            lblCompleteAddressValue.Font = valueFont;
            lblCompleteAddressValue.Margin = new Padding(0, 0, 10, 0);
            lblCompleteAddressValue.MinimumSize = new Size(0, 28);
            lblCompleteAddressValue.Name = "lblCompleteAddressValue";
            lblCompleteAddressValue.TextAlign = ContentAlignment.MiddleLeft;
            lblCompleteAddressValue.UseMnemonic = false;

            lblPurok.AutoSize = true;
            lblPurok.Dock = DockStyle.Fill;
            lblPurok.Margin = new Padding(10, 0, 10, 0);
            lblPurok.MinimumSize = new Size(0, 28);
            lblPurok.Name = "lblPurok";
            lblPurok.Text = "Purok";
            lblPurok.TextAlign = ContentAlignment.MiddleLeft;

            lblPurokValue.AutoSize = true;
            lblPurokValue.Dock = DockStyle.Fill;
            lblPurokValue.Font = valueFont;
            lblPurokValue.Margin = new Padding(0, 0, 10, 0);
            lblPurokValue.MinimumSize = new Size(0, 28);
            lblPurokValue.Name = "lblPurokValue";
            lblPurokValue.TextAlign = ContentAlignment.MiddleLeft;
            lblPurokValue.UseMnemonic = false;

            lblResidencyStart.AutoSize = true;
            lblResidencyStart.Dock = DockStyle.Fill;
            lblResidencyStart.Margin = new Padding(10, 0, 10, 0);
            lblResidencyStart.MinimumSize = new Size(0, 28);
            lblResidencyStart.Name = "lblResidencyStart";
            lblResidencyStart.Text = "Residency Start";
            lblResidencyStart.TextAlign = ContentAlignment.MiddleLeft;

            lblResidencyStartValue.AutoSize = true;
            lblResidencyStartValue.Dock = DockStyle.Fill;
            lblResidencyStartValue.Font = valueFont;
            lblResidencyStartValue.Margin = new Padding(0, 0, 10, 0);
            lblResidencyStartValue.MinimumSize = new Size(0, 28);
            lblResidencyStartValue.Name = "lblResidencyStartValue";
            lblResidencyStartValue.TextAlign = ContentAlignment.MiddleLeft;
            lblResidencyStartValue.UseMnemonic = false;

            tlpResidencyInformation.Controls.Add(lblEmail, 0, 0);
            tlpResidencyInformation.Controls.Add(lblEmailValue, 1, 0);
            tlpResidencyInformation.Controls.Add(lblContactNumber, 0, 1);
            tlpResidencyInformation.Controls.Add(lblContactNumberValue, 1, 1);
            tlpResidencyInformation.Controls.Add(lblCompleteAddress, 0, 2);
            tlpResidencyInformation.Controls.Add(lblCompleteAddressValue, 1, 2);
            tlpResidencyInformation.Controls.Add(lblPurok, 0, 3);
            tlpResidencyInformation.Controls.Add(lblPurokValue, 1, 3);
            tlpResidencyInformation.Controls.Add(lblResidencyStart, 0, 4);
            tlpResidencyInformation.Controls.Add(lblResidencyStartValue, 1, 4);

            lblAccountInformation.BackColor = sectionColor;
            lblAccountInformation.Dock = DockStyle.Top;
            lblAccountInformation.Font = sectionFont;
            lblAccountInformation.ForeColor = primaryColor;
            lblAccountInformation.Height = 32;
            lblAccountInformation.Margin = Padding.Empty;
            lblAccountInformation.Name = "lblAccountInformation";
            lblAccountInformation.Padding = new Padding(10, 0, 0, 0);
            lblAccountInformation.Text = "Account Information";
            lblAccountInformation.TextAlign = ContentAlignment.MiddleLeft;

            tlpAccountInformation.AutoSize = true;
            tlpAccountInformation.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tlpAccountInformation.ColumnCount = 2;
            tlpAccountInformation.Dock = DockStyle.Top;
            tlpAccountInformation.Font = new Font("Arial Rounded MT Bold", 10F);
            tlpAccountInformation.ForeColor = primaryColor;
            tlpAccountInformation.Margin = new Padding(0, 4, 0, 0);
            tlpAccountInformation.Name = "tlpAccountInformation";
            tlpAccountInformation.RowCount = 3;
            tlpAccountInformation.TabIndex = 2;

            tlpAccountInformation.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35F));
            tlpAccountInformation.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65F));
            tlpAccountInformation.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpAccountInformation.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpAccountInformation.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            lblRegistrationDate.AutoSize = true;
            lblRegistrationDate.Dock = DockStyle.Fill;
            lblRegistrationDate.Margin = new Padding(10, 0, 10, 0);
            lblRegistrationDate.MinimumSize = new Size(0, 28);
            lblRegistrationDate.Name = "lblRegistrationDate";
            lblRegistrationDate.Text = "Registration Date";
            lblRegistrationDate.TextAlign = ContentAlignment.MiddleLeft;

            lblRegistrationDateValue.AutoSize = true;
            lblRegistrationDateValue.Dock = DockStyle.Fill;
            lblRegistrationDateValue.Font = valueFont;
            lblRegistrationDateValue.Margin = new Padding(0, 0, 10, 0);
            lblRegistrationDateValue.MinimumSize = new Size(0, 28);
            lblRegistrationDateValue.Name = "lblRegistrationDateValue";
            lblRegistrationDateValue.TextAlign = ContentAlignment.MiddleLeft;
            lblRegistrationDateValue.UseMnemonic = false;

            lblProfileCompletionStatus.AutoSize = true;
            lblProfileCompletionStatus.Dock = DockStyle.Fill;
            lblProfileCompletionStatus.Margin = new Padding(10, 0, 10, 0);
            lblProfileCompletionStatus.MinimumSize = new Size(0, 28);
            lblProfileCompletionStatus.Name = "lblProfileCompletionStatus";
            lblProfileCompletionStatus.Text = "Profile Completion Status";
            lblProfileCompletionStatus.TextAlign = ContentAlignment.MiddleLeft;

            lblProfileCompletionStatusValue.AutoSize = true;
            lblProfileCompletionStatusValue.Dock = DockStyle.Fill;
            lblProfileCompletionStatusValue.Font = valueFont;
            lblProfileCompletionStatusValue.Margin = new Padding(0, 0, 10, 0);
            lblProfileCompletionStatusValue.MinimumSize = new Size(0, 28);
            lblProfileCompletionStatusValue.Name = "lblProfileCompletionStatusValue";
            lblProfileCompletionStatusValue.TextAlign = ContentAlignment.MiddleLeft;
            lblProfileCompletionStatusValue.UseMnemonic = false;

            lblAccountStatus.AutoSize = true;
            lblAccountStatus.Dock = DockStyle.Fill;
            lblAccountStatus.Margin = new Padding(10, 0, 10, 0);
            lblAccountStatus.MinimumSize = new Size(0, 28);
            lblAccountStatus.Name = "lblAccountStatus";
            lblAccountStatus.Text = "Account Status";
            lblAccountStatus.TextAlign = ContentAlignment.MiddleLeft;

            lblAccountStatusValue.AutoSize = true;
            lblAccountStatusValue.Dock = DockStyle.Fill;
            lblAccountStatusValue.Font = valueFont;
            lblAccountStatusValue.Margin = new Padding(0, 0, 10, 0);
            lblAccountStatusValue.MinimumSize = new Size(0, 28);
            lblAccountStatusValue.Name = "lblAccountStatusValue";
            lblAccountStatusValue.TextAlign = ContentAlignment.MiddleLeft;
            lblAccountStatusValue.UseMnemonic = false;

            tlpAccountInformation.Controls.Add(lblRegistrationDate, 0, 0);
            tlpAccountInformation.Controls.Add(lblRegistrationDateValue, 1, 0);
            tlpAccountInformation.Controls.Add(lblProfileCompletionStatus, 0, 1);
            tlpAccountInformation.Controls.Add(lblProfileCompletionStatusValue, 1, 1);
            tlpAccountInformation.Controls.Add(lblAccountStatus, 0, 2);
            tlpAccountInformation.Controls.Add(lblAccountStatusValue, 1, 2);

            tlpSections.Controls.Add(lblPersonalInformation, 0, 0);
            tlpSections.Controls.Add(tlpPersonalInformation, 0, 1);
            tlpSections.Controls.Add(lblResidencyInformation, 0, 2);
            tlpSections.Controls.Add(tlpResidencyInformation, 0, 3);
            tlpSections.Controls.Add(lblAccountInformation, 0, 4);
            tlpSections.Controls.Add(tlpAccountInformation, 0, 5);
            pnlContent.Controls.Add(tlpSections);

            pnlFooter.Dock = DockStyle.Bottom;
            pnlFooter.Name = "pnlFooter";
            pnlFooter.Size = new Size(834, 66);
            pnlFooter.TabIndex = 1;

            btnToggleAccount.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnToggleAccount.BorderRadius = 5;
            btnToggleAccount.DisabledState.FillColor = Color.FromArgb(226, 232, 240);
            btnToggleAccount.DisabledState.ForeColor = Color.FromArgb(71, 85, 105);
            btnToggleAccount.Enabled = false;
            btnToggleAccount.FillColor = primaryColor;
            btnToggleAccount.Font = new Font("Arial Rounded MT Bold", 9.75F, FontStyle.Regular);
            btnToggleAccount.ForeColor = Color.White;
            btnToggleAccount.Location = new Point(598, 11);
            btnToggleAccount.Name = "btnToggleAccount";
            btnToggleAccount.Size = new Size(208, 40);
            btnToggleAccount.TabIndex = 1;
            btnToggleAccount.Text = "Change Account Status";

            btnClose.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnClose.BorderColor = primaryColor;
            btnClose.BorderRadius = 5;
            btnClose.BorderThickness = 1;
            btnClose.DialogResult = DialogResult.Cancel;
            btnClose.FillColor = Color.White;
            btnClose.Font = new Font("Arial Rounded MT Bold", 9.75F, FontStyle.Regular);
            btnClose.ForeColor = primaryColor;
            btnClose.Location = new Point(482, 11);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(104, 40);
            btnClose.TabIndex = 0;
            btnClose.Text = "Close";

            pnlFooter.Controls.Add(btnClose);
            pnlFooter.Controls.Add(btnToggleAccount);

            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.White;
            CancelButton = btnClose;
            Font = new Font("Arial Rounded MT Bold", 9.75F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "AdminResidentDetailsForm";
            ShowInTaskbar = false;
            Size = new Size(850, 650);
            StartPosition = FormStartPosition.CenterParent;
            Text = "Resident Details";

            Controls.Add(pnlContent);
            Controls.Add(pnlFooter);
            Controls.Add(pnlHeader);

            tlpPersonalInformation.ResumeLayout(false);
            tlpPersonalInformation.PerformLayout();
            tlpResidencyInformation.ResumeLayout(false);
            tlpResidencyInformation.PerformLayout();
            tlpAccountInformation.ResumeLayout(false);
            tlpAccountInformation.PerformLayout();
            tlpSections.ResumeLayout(false);
            tlpSections.PerformLayout();
            pnlContent.ResumeLayout(false);
            pnlContent.PerformLayout();
            pnlFooter.ResumeLayout(false);
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            ResumeLayout(true);
        }

        private Panel pnlHeader;
        private Guna2HtmlLabel lblTitle;
        private Panel pnlContent;
        private TableLayoutPanel tlpSections;
        private Label lblPersonalInformation;
        private TableLayoutPanel tlpPersonalInformation;
        private Label lblResidentID;
        private Label lblResidentIDValue;
        private Label lblFullName;
        private Label lblFullNameValue;
        private Label lblDateOfBirth;
        private Label lblDateOfBirthValue;
        private Label lblAge;
        private Label lblAgeValue;
        private Label lblSex;
        private Label lblSexValue;
        private Label lblCivilStatus;
        private Label lblCivilStatusValue;
        private Label lblCitizenship;
        private Label lblCitizenshipValue;
        private Label lblOccupation;
        private Label lblOccupationValue;
        private Label lblResidencyInformation;
        private TableLayoutPanel tlpResidencyInformation;
        private Label lblEmail;
        private Label lblEmailValue;
        private Label lblContactNumber;
        private Label lblContactNumberValue;
        private Label lblCompleteAddress;
        private Label lblCompleteAddressValue;
        private Label lblPurok;
        private Label lblPurokValue;
        private Label lblResidencyStart;
        private Label lblResidencyStartValue;
        private Label lblAccountInformation;
        private TableLayoutPanel tlpAccountInformation;
        private Label lblRegistrationDate;
        private Label lblRegistrationDateValue;
        private Label lblProfileCompletionStatus;
        private Label lblProfileCompletionStatusValue;
        private Label lblAccountStatus;
        private Label lblAccountStatusValue;
        private Panel pnlFooter;
        private Guna2Button btnToggleAccount;
        private Guna2Button btnClose;
    }
}
