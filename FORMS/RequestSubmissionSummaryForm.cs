namespace Barangay_E_Service_System.FORMS.Resident
{
    public class RequestSubmissionSummaryForm : ResponsiveDialog
    {
        private RequestSubmissionSummaryForm(string title, string summary)
        {
            Color navy = Color.FromArgb(18, 52, 86);
            Text = title;
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.Sizable;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            Font = new Font("Segoe UI", 10F);
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(650, 515);
            BackColor = Color.White;

            var heading = new Label
            {
                Text = title,
                Dock = DockStyle.Top,
                Height = 66,
                Padding = new Padding(20, 0, 0, 0),
                BackColor = navy,
                ForeColor = Color.White,
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Segoe UI", 17F, FontStyle.Bold)
            };
            var summaryBox = new TextBox
            {
                Text = summary,
                Location = new Point(20, 86),
                Size = new Size(610, 352),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                Multiline = true,
                ReadOnly = true,
                ScrollBars = ScrollBars.Vertical,
                BackColor = Color.White,
                ForeColor = navy,
                TabStop = false
            };
            var goBack = new Button
            {
                Text = "Go Back",
                Location = new Point(306, 455),
                Size = new Size(132, 38),
                Anchor = AnchorStyles.Bottom | AnchorStyles.Right,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.White,
                ForeColor = navy,
                DialogResult = DialogResult.Cancel
            };
            var confirm = new Button
            {
                Text = "Confirm Submission",
                Location = new Point(450, 455),
                Size = new Size(180, 38),
                Anchor = AnchorStyles.Bottom | AnchorStyles.Right,
                FlatStyle = FlatStyle.Flat,
                BackColor = navy,
                ForeColor = Color.White,
                DialogResult = DialogResult.OK
            };

            Controls.AddRange(new Control[] { heading, summaryBox, goBack, confirm });
            ConfigureDialog(450, 315);
            CancelButton = goBack;
            ActiveControl = goBack;
        }

        internal static bool Review(IWin32Window owner, string requestType, string? referenceID,
            params (string Label, string? Value)[] details)
        {
            var lines = new List<string> { "Request type: " + requestType };
            bool isEdit = !string.IsNullOrWhiteSpace(referenceID);
            if (isEdit)
                lines.Add("Reference ID: " + referenceID);

            foreach (var detail in details)
            {
                string value = string.IsNullOrWhiteSpace(detail.Value) ? "None" : detail.Value;
                lines.Add(detail.Label + ": " + value);
            }

            string title = isEdit ? "Review Changes" : "Review Submission";
            using var form = new RequestSubmissionSummaryForm(title, string.Join("\r\n\r\n", lines));
            return form.ShowDialog(owner) == DialogResult.OK;
        }

        internal static string FileNames(ListBox documents)
        {
            return string.Join("\r\n", documents.Items.Cast<object>().Select(item => item.ToString()));
        }


        internal static void ShowSaved(IWin32Window owner, string referenceID, bool isEdit = false)
        {
            string message = isEdit ? "Request updated successfully!" : "Request submitted successfully!";
            MessageBox.Show(owner, message + "\n\nReference ID: " + referenceID + "\nStatus: Pending",
                "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
