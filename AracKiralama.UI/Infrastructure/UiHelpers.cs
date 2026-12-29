using System.Drawing.Drawing2D;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Grid;

namespace AracKiralama.UI.Infrastructure;

public static class UiHelpers
{
    public static void ConfigureGrid(GridControl grid, GridView view)
    {
        view.OptionsBehavior.Editable = false;
        view.OptionsBehavior.ReadOnly = true;
        view.OptionsView.ShowGroupPanel = false;
        view.OptionsView.ShowIndicator = false;
        view.OptionsView.ShowVerticalLines = DefaultBoolean.False;
        view.OptionsView.ShowHorizontalLines = DefaultBoolean.True;
        view.OptionsView.ShowAutoFilterRow = false;
        view.OptionsView.EnableAppearanceEvenRow = true;
        view.OptionsView.ColumnAutoWidth = true;
        view.OptionsSelection.EnableAppearanceFocusedCell = false;
        view.FocusRectStyle = DrawFocusRectStyle.None;
        view.RowHeight = 40;
        view.ColumnPanelRowHeight = 38;
        view.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
        grid.Dock = DockStyle.Fill;

        ApplyGridTheme(view);
    }

    public static void ApplyGridTheme(GridView view)
    {
        view.Appearance.Row.BackColor = ThemeManager.CardBack;
        view.Appearance.Row.ForeColor = ThemeManager.TextPrimary;
        view.Appearance.Row.Font = new Font("Segoe UI", 9.5F);
        view.Appearance.EvenRow.BackColor = ThemeManager.GridEvenRow;
        view.Appearance.EvenRow.ForeColor = ThemeManager.TextPrimary;
        view.Appearance.HorzLine.BackColor = ThemeManager.GridDivider;
        view.Appearance.Empty.BackColor = ThemeManager.CardBack;

        view.Appearance.HeaderPanel.BackColor = ThemeManager.CardBack;
        view.Appearance.HeaderPanel.ForeColor = ThemeManager.TextMuted;
        view.Appearance.HeaderPanel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        view.Appearance.HeaderPanel.Options.UseBackColor = true;
        view.Appearance.HeaderPanel.Options.UseForeColor = true;
        view.Appearance.HeaderPanel.Options.UseFont = true;

        view.Appearance.FocusedRow.BackColor = ThemeManager.NavActiveBack;
        view.Appearance.FocusedRow.ForeColor = ThemeManager.TextPrimary;
        view.Appearance.HideSelectionRow.BackColor = ThemeManager.NavActiveBack;
        view.Appearance.HideSelectionRow.ForeColor = ThemeManager.TextPrimary;
    }

    public static void DrawPillCell(RowCellCustomDrawEventArgs e, string text, Color backColor, Color foreColor)
    {
        e.DefaultDraw();
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

        // Clear background inside cell
        using (var clearBrush = new SolidBrush(e.Appearance.BackColor))
        {
            e.Graphics.FillRectangle(clearBrush, e.Bounds);
        }

        using var font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        var textSize = TextRenderer.MeasureText(text, font);
        var pillWidth = Math.Min(e.Bounds.Width - 12, textSize.Width + 18);
        var pillHeight = 24;
        var pillRect = new Rectangle(
            e.Bounds.X + 6,
            e.Bounds.Y + (e.Bounds.Height - pillHeight) / 2,
            Math.Max(48, pillWidth),
            pillHeight);

        using var path = CreateRoundedRect(pillRect, 12);
        using var brush = new SolidBrush(backColor);
        e.Graphics.FillPath(brush, path);

        TextRenderer.DrawText(
            e.Graphics,
            text,
            font,
            pillRect,
            foreColor,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);

        e.Handled = true;
    }

    public static GraphicsPath CreateRoundedRect(Rectangle bounds, int radius)
    {
        var path = new GraphicsPath();
        var d = radius * 2;
        path.AddArc(bounds.X, bounds.Y, d, d, 180, 90);
        path.AddArc(bounds.Right - d, bounds.Y, d, d, 270, 90);
        path.AddArc(bounds.Right - d, bounds.Bottom - d, d, d, 0, 90);
        path.AddArc(bounds.X, bounds.Bottom - d, d, d, 90, 90);
        path.CloseFigure();
        return path;
    }

    public static Panel CreatePageHeader(string breadcrumb, string title, string subtitle, out Label lblBreadcrumb, out Label lblTitle, out Label lblSub)
    {
        var header = new Panel { Dock = DockStyle.Top, Height = 92, Padding = new Padding(4, 2, 4, 8) };
        lblBreadcrumb = new Label
        {
            Text = breadcrumb,
            Font = new Font("Segoe UI", 9F),
            ForeColor = ThemeManager.TextMuted,
            AutoSize = true,
            Location = new Point(4, 2)
        };
        lblTitle = new Label
        {
            Text = title,
            Font = new Font("Segoe UI", 19F, FontStyle.Bold),
            ForeColor = ThemeManager.TextPrimary,
            AutoSize = true,
            Location = new Point(2, 22)
        };
        lblSub = new Label
        {
            Text = subtitle,
            Font = new Font("Segoe UI", 9.5F),
            ForeColor = ThemeManager.TextMuted,
            AutoSize = true,
            Location = new Point(4, 62)
        };
        header.Controls.AddRange([lblBreadcrumb, lblTitle, lblSub]);
        return header;
    }

    public static RoundedCardPanel CreateCardPanel() => new() { Dock = DockStyle.Fill, Padding = new Padding(14) };

    public static Button CreatePrimaryButton(string text, int width = 140)
    {
        var btn = new Button
        {
            Text = text,
            Width = width,
            Height = 36,
            FlatStyle = FlatStyle.Flat,
            BackColor = ThemeManager.Primary,
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 9.25F, FontStyle.Bold),
            Cursor = Cursors.Hand,
            Margin = new Padding(0, 0, 8, 0)
        };
        btn.FlatAppearance.BorderSize = 0;
        btn.FlatAppearance.MouseOverBackColor = ThemeManager.PrimaryHover;
        return btn;
    }

    public static Button CreateOutlineButton(string text, int width = 130, bool danger = false)
    {
        var accent = danger ? ThemeManager.Danger : ThemeManager.CardBorder;
        var fore = danger ? ThemeManager.Danger : ThemeManager.TextPrimary;
        var btn = new Button
        {
            Text = text,
            Width = width,
            Height = 36,
            FlatStyle = FlatStyle.Flat,
            BackColor = ThemeManager.OutlineBtnBack,
            ForeColor = fore,
            Font = new Font("Segoe UI", 9.25F, FontStyle.Regular),
            Cursor = Cursors.Hand,
            Margin = new Padding(0, 0, 8, 0),
            Tag = danger ? "danger" : "outline"
        };
        btn.FlatAppearance.BorderSize = 1;
        btn.FlatAppearance.BorderColor = accent;
        btn.FlatAppearance.MouseOverBackColor = ThemeManager.NavHoverBack;
        return btn;
    }

    public static void RefreshButtonTheme(Control container)
    {
        foreach (Control c in container.Controls)
        {
            if (c is Button btn && btn.Tag is string tag)
            {
                if (tag == "outline")
                {
                    btn.BackColor = ThemeManager.OutlineBtnBack;
                    btn.ForeColor = ThemeManager.TextPrimary;
                    btn.FlatAppearance.BorderColor = ThemeManager.CardBorder;
                    btn.FlatAppearance.MouseOverBackColor = ThemeManager.NavHoverBack;
                }
                else if (tag == "danger")
                {
                    btn.BackColor = ThemeManager.OutlineBtnBack;
                    btn.ForeColor = ThemeManager.Danger;
                    btn.FlatAppearance.BorderColor = ThemeManager.Danger;
                    btn.FlatAppearance.MouseOverBackColor = ThemeManager.IsDark ? Color.FromArgb(69, 10, 10) : Color.FromArgb(254, 242, 242);
                }
            }
            if (c.HasChildren)
                RefreshButtonTheme(c);
        }
    }

    public static SimpleButton CreateToolbarButton(string text, int width = 120)
    {
        var btn = new SimpleButton
        {
            Text = text,
            Width = width,
            Height = 34,
            Margin = new Padding(0, 0, 6, 0)
        };
        return btn;
    }

    public static TextEdit CreateSearchBox(string placeholder, int width = 220)
    {
        var txt = new TextEdit
        {
            Width = width,
            Height = 34,
            Margin = new Padding(0, 2, 8, 0)
        };
        txt.Properties.NullValuePrompt = placeholder;
        txt.Properties.NullValuePromptShowForEmptyValue = true;
        txt.Font = new Font("Segoe UI", 9.5F);
        return txt;
    }

    public static void ExportGrid(GridControl grid, string defaultFileName, bool pdf = false)
    {
        using var dialog = new SaveFileDialog
        {
            FileName = defaultFileName,
            Filter = pdf ? "PDF Dosyası (*.pdf)|*.pdf" : "Excel Dosyası (*.xlsx)|*.xlsx"
        };

        if (dialog.ShowDialog() != DialogResult.OK) return;

        try
        {
            if (pdf)
                grid.ExportToPdf(dialog.FileName);
            else
                grid.ExportToXlsx(dialog.FileName);

            XtraMessageBox.Show($"Dosya kaydedildi:\n{dialog.FileName}", "Dışa Aktarma", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            ShowError("Dışa aktarma başarısız: " + ex.Message);
        }
    }

    public static void ConfigureLookUp(
        LookUpEdit lookUp,
        object dataSource,
        string valueMember,
        string displayMember,
        string nullText,
        int popupWidth,
        params (string Field, string Caption, int Width)[] columns)
    {
        lookUp.Properties.Columns.Clear();
        lookUp.Properties.DataSource = dataSource;
        lookUp.Properties.ValueMember = valueMember;
        lookUp.Properties.DisplayMember = displayMember;
        lookUp.Properties.NullText = nullText;
        lookUp.Properties.ShowFooter = false;
        lookUp.Properties.ShowHeader = columns.Length > 1;
        lookUp.Properties.ShowLines = false;
        lookUp.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
        lookUp.Properties.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup;
        lookUp.Properties.PopupWidth = popupWidth;
        foreach (var (field, caption, width) in columns)
        {
            lookUp.Properties.Columns.Add(new DevExpress.XtraEditors.Controls.LookUpColumnInfo(field, caption, width));
        }
    }

    public static void ShowError(string message, string title = "Hata") =>
        XtraMessageBox.Show(message, title, MessageBoxButtons.OK, MessageBoxIcon.Error);

    public static void ShowInfo(string message, string title = "Bilgi") =>
        XtraMessageBox.Show(message, title, MessageBoxButtons.OK, MessageBoxIcon.Information);

    public static bool Confirm(string message, string title = "Onay") =>
        XtraMessageBox.Show(message, title, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;

    public static int? GetSelectedIntId(GridView view, string columnName = "Id")
    {
        if (view.FocusedRowHandle < 0) return null;
        var val = view.GetRowCellValue(view.FocusedRowHandle, columnName);
        return val is int id ? id : null;
    }

    public static RoundedCardPanel CreateKpiCard(string title, string value, Color accentColor)
    {
        var card = new RoundedCardPanel { Dock = DockStyle.Fill, Margin = new Padding(5), Padding = new Padding(12, 10, 12, 10), AccentColor = accentColor };
        var lblTitle = new Label
        {
            Text = title,
            Font = new Font("Segoe UI", 8F, FontStyle.Bold),
            ForeColor = ThemeManager.TextMuted,
            Dock = DockStyle.Top,
            Height = 20,
            AutoEllipsis = true
        };
        var lblVal = new Label
        {
            Text = value,
            Font = new Font("Segoe UI", 14.5F, FontStyle.Bold),
            ForeColor = ThemeManager.TextPrimary,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft,
            AutoEllipsis = true
        };

        void AutoFitFont()
        {
            if (lblVal.Width <= 20) return;
            for (float size = 15f; size >= 9.5f; size -= 1f)
            {
                using var testFont = new Font("Segoe UI", size, FontStyle.Bold);
                var measured = TextRenderer.MeasureText(lblVal.Text, testFont);
                if (measured.Width <= lblVal.Width - 6)
                {
                    lblVal.Font = new Font("Segoe UI", size, FontStyle.Bold);
                    return;
                }
            }
            lblVal.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        }

        lblVal.Resize += (_, _) => AutoFitFont();
        card.Controls.Add(lblVal);
        card.Controls.Add(lblTitle);
        AutoFitFont();
        return card;
    }
}

public sealed class RoundedCardPanel : Panel
{
    [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
    public int CornerRadius { get; set; } = 12;

    [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
    public Color? AccentColor { get; set; }

    public RoundedCardPanel()
    {
        DoubleBuffered = true;
        BackColor = Color.Transparent;
    }

    protected override void OnPaintBackground(PaintEventArgs e)
    {
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        var parentBack = Parent?.BackColor ?? ThemeManager.CanvasBack;
        e.Graphics.Clear(parentBack);

        var rect = new Rectangle(1, 1, Math.Max(2, Width - 3), Math.Max(2, Height - 3));
        using var path = UiHelpers.CreateRoundedRect(rect, CornerRadius);
        using var fill = new SolidBrush(ThemeManager.CardBack);
        e.Graphics.FillPath(fill, path);

        using var border = new Pen(AccentColor ?? ThemeManager.CardBorder, AccentColor.HasValue ? 1.5f : 1f);
        e.Graphics.DrawPath(border, path);
    }
}
