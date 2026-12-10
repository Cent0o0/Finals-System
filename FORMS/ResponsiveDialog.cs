namespace Barangay_E_Service_System;

public class ResponsiveDialog : Form
{
    protected void ConfigureDialog(int minimumContentWidth, int minimumContentHeight)
    {
        ResponsiveLayout.ScrollContent(this, minimumContentWidth, minimumContentHeight);
    }

    protected override void OnLoad(EventArgs e)
    {
        FitToOwner(this, Owner);
        CenterToParent();
        ConstrainToWorkArea(Owner);
        base.OnLoad(e);
    }

    protected override void OnDpiChanged(DpiChangedEventArgs e)
    {
        base.OnDpiChanged(e);
        FitToOwner(this, this);
        ConstrainToWorkArea(this);
    }

    internal static void FitToOwner(Form dialog, Control? owner)
    {
        Rectangle area = Screen.FromControl(owner ?? dialog).WorkingArea;
        dialog.MinimumSize = new Size(Math.Min(dialog.LogicalToDeviceUnits(360), area.Width),
            Math.Min(dialog.LogicalToDeviceUnits(250), area.Height));
        dialog.Size = new Size(Math.Min(dialog.Width, area.Width), Math.Min(dialog.Height, area.Height));
    }

    private void ConstrainToWorkArea(Control? owner)
    {
        Rectangle area = Screen.FromControl(owner ?? this).WorkingArea;
        Location = new Point(Math.Clamp(Left, area.Left, area.Right - Width),
            Math.Clamp(Top, area.Top, area.Bottom - Height));
    }
}
