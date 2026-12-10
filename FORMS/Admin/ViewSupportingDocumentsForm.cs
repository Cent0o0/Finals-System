using System.Windows.Forms;

namespace Barangay_E_Service_System.FORMS.Admin
{
    public partial class ViewSupportingDocumentsForm : ResponsiveDialog
    {
        public ViewSupportingDocumentsForm()
        {
            InitializeComponent();
            ConfigureLayout();
        }
        private void ConfigureLayout()
        {
            ConfigureDialog(440, 310);
        }
    }
}
