using Guna.UI2.WinForms;

namespace Barangay_E_Service_System;

internal static class ResponsiveLayout
{
    // Anchoring right/bottom directly to an AutoScroll panel suppresses scrolling
    // in WinForms. Keep those anchors on a separate panel inside the viewport.
    public static Panel ScrollContent(ScrollableControl host, int minimumWidth, int minimumHeight)
    {
        host.SuspendLayout();
        host.AutoScroll = false;
        host.AutoScrollMinSize = Size.Empty;
        host.AutoScrollMargin = Size.Empty;

        var viewport = new ContentViewport(host.ClientSize, minimumWidth, minimumHeight)
        {
            Dock = DockStyle.Fill,
            BackColor = Color.Transparent,
            TabIndex = 0
        };
        Panel content = viewport.Content;
        content.SuspendLayout();
        foreach (Control child in host.Controls.Cast<Control>().ToArray())
            content.Controls.Add(child);

        host.Controls.Add(viewport);
        viewport.BringToFront();
        content.ResumeLayout();
        host.ResumeLayout();
        return content;
    }

    public static void CenterCard(UserControl page, Control card, Size designSize)
    {
        Panel content = ScrollContent(page, designSize.Width + 32, designSize.Height + 32);
        card.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        void Center() => card.Location = new Point(
            (content.ClientSize.Width - card.Width) / 2, (content.ClientSize.Height - card.Height) / 2);
        content.SizeChanged += (_, _) => Center();
        card.SizeChanged += (_, _) => Center();
        Center();
    }

    // Preserve the designed rows and tab order while sharing the width among their fields.
    public static void ResizeFields(Panel content, int designWidth, int fixedLeft = 0,
        Control? trailingFieldButton = null)
    {
        int initialDpi = content.DeviceDpi;
        var fields = content.Controls.Cast<Control>()
            .Where(control => control.Left >= fixedLeft && control.Dock == DockStyle.None &&
                !(control is Guna2Button && control.Anchor == (AnchorStyles.Top | AnchorStyles.Right)))
            .Select(control => (Control: control, Bounds: control.Bounds,
                Stretch: !control.AutoSize && control is not ButtonBase
                    && control is not Guna2Button && control is not PictureBox
                    && control is not Guna2HtmlLabel))
            .ToArray();
        foreach (var field in fields)
            field.Control.Anchor = AnchorStyles.Top | AnchorStyles.Left;

        void Fit()
        {
            float dpi = (float)content.DeviceDpi / initialDpi;
            int inset = (int)Math.Round(fixedLeft * dpi);
            float widthRatio = (float)(content.ClientSize.Width - inset) / (designWidth - fixedLeft);
            content.SuspendLayout();
            foreach (var (control, bounds, stretch) in fields)
            {
                int left = inset + (int)Math.Round((bounds.Left - fixedLeft) * widthRatio);
                int right = inset + (int)Math.Round((bounds.Right - fixedLeft) * widthRatio);
                if (stretch)
                    control.SetBounds(left, 0, Math.Max(1, right - left), 0, BoundsSpecified.X | BoundsSpecified.Width);
                else
                    control.Left = control == trailingFieldButton ||
                        ((control is ButtonBase or Guna2Button) && bounds.Right >= 0.95 * designWidth)
                        ? right - control.Width : left;
            }
            content.ResumeLayout(false);
        }

        content.SizeChanged += (_, _) => Fit();
        content.DpiChangedAfterParent += (_, _) => Fit();
        Fit();
    }

    public static void CenterEmptyState(Control grid, Control label)
    {
        void Center() => label.Location = new Point(
            grid.Left + (grid.Width - label.Width) / 2, grid.Top + (grid.Height - label.Height) / 2);
        grid.SizeChanged += (_, _) => Center();
        label.SizeChanged += (_, _) => Center();
        label.BringToFront();
        Center();
    }

    public static void ConfigureSidebar(ScrollableControl sidebar, Control heading, int minimumHeight)
    {
        Panel content = ScrollContent(sidebar, 0, minimumHeight);
        heading.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        void FitHeading() => heading.Width = Math.Max(1,
            content.ClientSize.Width - heading.Left - content.LogicalToDeviceUnits(10));
        content.ClientSizeChanged += (_, _) => FitHeading();
        FitHeading();
    }

    public static void ConfigureCertificate(UserControl page, Control header, Control title,
        Control instruction, Panel body, int height, Control? trailingFieldButton = null)
    {
        instruction.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        Point originalTitle = title.Location;
        int initialDpi = header.DeviceDpi;
        void FitHeader()
        {
            float scale = (float)header.DeviceDpi / initialDpi;
            int inset = header.LogicalToDeviceUnits(34);
            int right = header.ClientSize.Width - inset - instruction.Width;
            bool inline = right >= inset + title.Width + header.LogicalToDeviceUnits(16);
            title.Location = new Point(inset, inline ? (int)Math.Round(originalTitle.Y * scale) : header.LogicalToDeviceUnits(8));
            instruction.Location = inline
                ? new Point(right, (header.Height - instruction.Height) / 2)
                : new Point(inset, title.Bottom + header.LogicalToDeviceUnits(4));
        }
        header.SizeChanged += (_, _) => FitHeader();
        header.DpiChangedAfterParent += (_, _) => FitHeader();
        FitHeader();

        int designWidth = body.Width;
        body.AutoScroll = false;
        ScrollContent(page, 790, height + 84);
        ResizeFields(body, designWidth, trailingFieldButton: trailingFieldButton);
    }

    public static void AddActivityFilters(Panel content, params Control[] buttons)
    {
        var row = new TableLayoutPanel
        {
            Bounds = new Rectangle(buttons[0].Left, buttons[0].Top,
                buttons[^1].Right - buttons[0].Left, buttons[0].Height),
            Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
            ColumnCount = buttons.Length,
            RowCount = 1,
            TabIndex = buttons[0].TabIndex
        };
        row.SuspendLayout();
        for (int column = 0; column < buttons.Length; column++)
        {
            Control button = buttons[column];
            row.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F / buttons.Length));
            button.Anchor = column == buttons.Length - 1
                ? AnchorStyles.Right : AnchorStyles.Left;
            button.Margin = Padding.Empty;
            row.Controls.Add(button, column, 0);
        }
        content.Controls.Add(row);
        row.ResumeLayout();
    }

    public static void AddCardRow(Panel content, params Control[] cards)
    {
        Control first = cards[0];
        int gap = cards[1].Left - first.Right;
        int right = content.Width - cards[^1].Right;
        var row = new TableLayoutPanel
        {
            Bounds = new Rectangle(first.Left, first.Top, content.Width - first.Left - right, first.Height),
            Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
            ColumnCount = cards.Length,
            RowCount = 1,
            TabIndex = first.TabIndex
        };
        row.SuspendLayout();
        for (int i = 0; i < cards.Length; i++)
        {
            Control card = cards[i];
            row.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F / cards.Length));
            foreach (Control label in card.Controls)
                label.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            card.Dock = DockStyle.Fill;
            card.Margin = new Padding(i == 0 ? 0 : gap / 2, 0, i == cards.Length - 1 ? 0 : gap - gap / 2, 0);
            row.Controls.Add(card, i, 0);
        }
        content.Controls.Add(row);
        row.ResumeLayout();
    }

    public static void AddCardGallery(UserControl page, Control header, params Control[] cards)
    {
        header.Dock = DockStyle.Top;
        ScrollContent(page, 520, 300);
        Control canvas = header.Parent!;
        var gallery = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            AutoScroll = true,
            Padding = new Padding(10, 0, 10, 0),
            WrapContents = true,
            TabIndex = cards[0].TabIndex
        };
        canvas.SuspendLayout();
        foreach (Control card in cards)
        {
            foreach (Control child in card.Controls)
                if (child is not Guna2Button)
                    child.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            card.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            card.Margin = new Padding(13, 40, 14, 42);
            gallery.Controls.Add(card);
        }
        void Fit()
        {
            int available = gallery.ClientSize.Width - gallery.Padding.Horizontal;
            int margin = cards[0].Margin.Horizontal;
            int columns = Math.Clamp(available / (gallery.LogicalToDeviceUnits(280) + margin), 1, 3);
            int width = Math.Max(gallery.LogicalToDeviceUnits(250), available / columns - margin);
            gallery.SuspendLayout();
            foreach (Control card in cards)
                card.Width = width;
            gallery.ResumeLayout();
        }
        gallery.ClientSizeChanged += (_, _) => Fit();
        gallery.DpiChangedAfterParent += (_, _) => Fit();
        canvas.Controls.Add(gallery);
        gallery.BringToFront();
        canvas.ResumeLayout();
        Fit();
    }

    private sealed class ContentViewport : Panel
    {
        private readonly int minimumWidth;
        private readonly int minimumHeight;

        public Panel Content { get; }

        public ContentViewport(Size designSize, int minimumWidth, int minimumHeight)
        {
            this.minimumWidth = minimumWidth;
            this.minimumHeight = minimumHeight;
            Content = new Panel { Size = designSize, BackColor = Color.Transparent, Margin = Padding.Empty };
            Controls.Add(Content);
            AutoScroll = true;
        }

        protected override void OnLayout(LayoutEventArgs e)
        {
            if (Parent != null && Content != null)
            {
                int minWidth = LogicalToDeviceUnits(minimumWidth);
                int minHeight = LogicalToDeviceUnits(minimumHeight);
                int verticalBar = SystemInformation.GetVerticalScrollBarWidthForDpi(DeviceDpi);
                int horizontalBar = SystemInformation.GetHorizontalScrollBarHeightForDpi(DeviceDpi);
                bool vertical = minHeight > Height || (minWidth > Width && minHeight > Height - horizontalBar);
                bool horizontal = minWidth > Width - (vertical ? verticalBar : 0);
                Content.Size = new Size(Math.Max(minWidth, Width - (vertical ? verticalBar : 0)),
                    Math.Max(minHeight, Height - (horizontal ? horizontalBar : 0)));
            }
            base.OnLayout(e);
        }
    }
}
