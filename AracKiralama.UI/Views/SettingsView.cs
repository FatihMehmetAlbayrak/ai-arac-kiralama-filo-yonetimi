using AracKiralama.UI.Forms;
using AracKiralama.UI.Infrastructure;
using DevExpress.XtraEditors;

namespace AracKiralama.UI.Views;

public sealed class SettingsView : XtraUserControl, IRefreshableView, IThemableView
{
    private readonly AppServices _services;
    private readonly Label _lblBreadcrumb, _lblTitle, _lblSub;
    private readonly RoundedCardPanel _cardLang, _cardMode, _cardPalette, _cardInfo;
    private readonly Label _lblLangTitle, _lblLangDesc, _lblModeTitle, _lblPaletteTitle, _lblInfoTitle, _lblInfoBody, _lblSaved;
    private readonly Button _btnTr, _btnEn, _btnLight, _btnDark;
    private readonly List<(AppThemePalette Palette, Color Swatch, ThemeSwatchCard Card, string Key)> _paletteButtons = [];

    public SettingsView(AppServices services)
    {
        _services = services;

        var header = UiHelpers.CreatePageHeader(
            Localization.T("set_breadcrumb"),
            Localization.T("set_title"),
            Localization.T("set_sub"),
            out _lblBreadcrumb, out _lblTitle, out _lblSub);

        var scroll = new Panel { Dock = DockStyle.Fill, AutoScroll = true, Padding = new Padding(0, 4, 0, 8) };
        var stack = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            ColumnCount = 1,
            RowCount = 5
        };
        stack.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

        // 1) Dil Kartı
        _cardLang = new RoundedCardPanel { Dock = DockStyle.Top, Height = 128, Margin = new Padding(0, 0, 0, 12), Padding = new Padding(18, 14, 18, 14) };
        _lblLangTitle = new Label { Text = Localization.T("set_lang_title"), Font = new Font("Segoe UI", 11F, FontStyle.Bold), Dock = DockStyle.Top, Height = 26 };
        _lblLangDesc = new Label { Text = Localization.T("set_lang_desc"), Font = new Font("Segoe UI", 9F), Dock = DockStyle.Top, Height = 24 };
        var langFlow = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 42, WrapContents = false };
        _btnTr = new Button { Text = "🇹🇷  Türkçe", Width = 148, Height = 36, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), Cursor = Cursors.Hand, Margin = new Padding(0, 0, 10, 0) };
        _btnTr.Click += (_, _) => { Localization.SetLanguage("tr"); UpdateControlsState(); ShowSaved(); };
        _btnEn = new Button { Text = "🇬🇧  English", Width = 148, Height = 36, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), Cursor = Cursors.Hand };
        _btnEn.Click += (_, _) => { Localization.SetLanguage("en"); UpdateControlsState(); ShowSaved(); };
        langFlow.Controls.AddRange([_btnTr, _btnEn]);
        _cardLang.Controls.Add(langFlow);
        _cardLang.Controls.Add(_lblLangDesc);
        _cardLang.Controls.Add(_lblLangTitle);

        // 2) Görünüm Modu (Açık / Koyu)
        _cardMode = new RoundedCardPanel { Dock = DockStyle.Top, Height = 112, Margin = new Padding(0, 0, 0, 12), Padding = new Padding(18, 14, 18, 14) };
        _lblModeTitle = new Label { Text = Localization.T("set_mode_title"), Font = new Font("Segoe UI", 11F, FontStyle.Bold), Dock = DockStyle.Top, Height = 30 };
        var modeFlow = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 42, WrapContents = false };
        _btnLight = new Button { Text = Localization.T("set_mode_light"), Width = 160, Height = 36, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), Cursor = Cursors.Hand, Margin = new Padding(0, 0, 10, 0) };
        _btnLight.Click += (_, _) => { ThemeManager.ApplyLight(); ShowSaved(); };
        _btnDark = new Button { Text = Localization.T("set_mode_dark"), Width = 160, Height = 36, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), Cursor = Cursors.Hand };
        _btnDark.Click += (_, _) => { ThemeManager.ApplyDark(); ShowSaved(); };
        modeFlow.Controls.AddRange([_btnLight, _btnDark]);
        _cardMode.Controls.Add(modeFlow);
        _cardMode.Controls.Add(_lblModeTitle);

        // 3) Renk Temaları (Her biri Açık + Koyu destekli!)
        _cardPalette = new RoundedCardPanel { Dock = DockStyle.Top, Height = 132, Margin = new Padding(0, 0, 0, 12), Padding = new Padding(18, 14, 18, 14) };
        _lblPaletteTitle = new Label { Text = Localization.T("set_palette_title"), Font = new Font("Segoe UI", 11F, FontStyle.Bold), Dock = DockStyle.Top, Height = 30 };
        var palFlow = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 58, WrapContents = true };

        var defs = new[]
        {
            (AppThemePalette.Cobalt, Color.FromArgb(37, 99, 235), "palette_cobalt"),
            (AppThemePalette.Emerald, Color.FromArgb(5, 150, 105), "palette_emerald"),
            (AppThemePalette.Violet, Color.FromArgb(124, 58, 237), "palette_violet"),
            (AppThemePalette.Amber, Color.FromArgb(217, 119, 6), "palette_amber")
        };

        foreach (var (palette, color, key) in defs)
        {
            var card = new ThemeSwatchCard(color, Localization.T(key));
            card.Click += (_, _) => { ThemeManager.SetPalette(palette); ShowSaved(); };
            _paletteButtons.Add((palette, color, card, key));
            palFlow.Controls.Add(card);
        }

        _cardPalette.Controls.Add(palFlow);
        _cardPalette.Controls.Add(_lblPaletteTitle);

        // 4) Sistem Bilgisi
        _cardInfo = new RoundedCardPanel { Dock = DockStyle.Top, Height = 120, Margin = new Padding(0, 0, 0, 8), Padding = new Padding(18, 14, 18, 14) };
        _lblInfoTitle = new Label { Text = Localization.T("set_status_title"), Font = new Font("Segoe UI", 11F, FontStyle.Bold), Dock = DockStyle.Top, Height = 26 };
        _lblInfoBody = new Label { Font = new Font("Segoe UI", 9.25F), Dock = DockStyle.Fill, AutoEllipsis = true };
        _cardInfo.Controls.Add(_lblInfoBody);
        _cardInfo.Controls.Add(_lblInfoTitle);

        _lblSaved = new Label { Font = new Font("Segoe UI", 9F, FontStyle.Bold), ForeColor = ThemeManager.Success, Height = 24, AutoSize = true, Margin = new Padding(4, 4, 0, 0), Visible = false };

        stack.Controls.Add(_cardLang, 0, 0);
        stack.Controls.Add(_cardMode, 0, 1);
        stack.Controls.Add(_cardPalette, 0, 2);
        stack.Controls.Add(_cardInfo, 0, 3);
        stack.Controls.Add(_lblSaved, 0, 4);

        scroll.Controls.Add(stack);
        Controls.Add(scroll);
        Controls.Add(header);

        Localization.LanguageChanged += ApplyLocalization;
        ApplyTheme();
        ApplyLocalization();
    }

    private void ShowSaved()
    {
        _lblSaved.Text = "✓  " + Localization.T("set_saved");
        _lblSaved.Visible = true;
    }

    public void RefreshData() => UpdateInfoText();

    public void ApplyLocalization()
    {
        _lblBreadcrumb.Text = Localization.T("set_breadcrumb");
        _lblTitle.Text = Localization.T("set_title");
        _lblSub.Text = Localization.T("set_sub");
        _lblLangTitle.Text = Localization.T("set_lang_title");
        _lblLangDesc.Text = Localization.T("set_lang_desc");
        _lblModeTitle.Text = Localization.T("set_mode_title");
        _btnLight.Text = Localization.T("set_mode_light");
        _btnDark.Text = Localization.T("set_mode_dark");
        _lblPaletteTitle.Text = Localization.T("set_palette_title");
        _lblInfoTitle.Text = Localization.T("set_status_title");
        foreach (var (_, _, card, key) in _paletteButtons)
            card.SetLabel(Localization.T(key));
        UpdateInfoText();
        UpdateControlsState();
    }

    public void ApplyTheme()
    {
        BackColor = ThemeManager.CanvasBack;
        _lblBreadcrumb.ForeColor = ThemeManager.TextMuted;
        _lblTitle.ForeColor = ThemeManager.TextPrimary;
        _lblSub.ForeColor = ThemeManager.TextMuted;
        _lblLangTitle.ForeColor = ThemeManager.TextPrimary;
        _lblLangDesc.ForeColor = ThemeManager.TextMuted;
        _lblModeTitle.ForeColor = ThemeManager.TextPrimary;
        _lblPaletteTitle.ForeColor = ThemeManager.TextPrimary;
        _lblInfoTitle.ForeColor = ThemeManager.TextPrimary;
        _lblInfoBody.ForeColor = ThemeManager.TextMuted;
        UpdateControlsState();
        _cardLang.Invalidate();
        _cardMode.Invalidate();
        _cardPalette.Invalidate();
        _cardInfo.Invalidate();
    }

    private void UpdateControlsState()
    {
        StyleToggle(_btnTr, Localization.CurrentLanguage == "tr");
        StyleToggle(_btnEn, Localization.CurrentLanguage == "en");
        StyleToggle(_btnLight, !ThemeManager.IsDark);
        StyleToggle(_btnDark, ThemeManager.IsDark);

        foreach (var (palette, _, card, _) in _paletteButtons)
        {
            card.SetSelected(ThemeManager.CurrentPalette == palette);
        }
    }

    private static void StyleToggle(Button btn, bool active)
    {
        btn.BackColor = active ? ThemeManager.Primary : ThemeManager.OutlineBtnBack;
        btn.ForeColor = active ? Color.White : ThemeManager.TextPrimary;
        btn.FlatAppearance.BorderSize = active ? 0 : 1;
        btn.FlatAppearance.BorderColor = ThemeManager.CardBorder;
    }

    private void UpdateInfoText()
    {
        var aiText = _services.Ai.YapilandirildiMi ? Localization.T("status_ai_ready") : Localization.T("status_ai_missing");
        var mode = ThemeManager.IsDark ? Localization.T("set_mode_dark") : Localization.T("set_mode_light");
        _lblInfoBody.Text = $"Theme: {ThemeManager.CurrentPalette}  ({mode})\n" +
                            $"Language: {Localization.CurrentLanguage.ToUpperInvariant()}\n" +
                            $"AI: {aiText}";
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
            Localization.LanguageChanged -= ApplyLocalization;
        base.Dispose(disposing);
    }
}

internal sealed class ThemeSwatchCard : Control
{
    private readonly Color _swatchColor;
    private string _label;
    private bool _selected;
    private bool _hover;

    public ThemeSwatchCard(Color swatchColor, string label)
    {
        _swatchColor = swatchColor;
        _label = label;
        DoubleBuffered = true;
        Size = new Size(178, 42);
        Margin = new Padding(0, 0, 10, 8);
        Cursor = Cursors.Hand;

        MouseEnter += (_, _) => { _hover = true; Invalidate(); };
        MouseLeave += (_, _) => { _hover = false; Invalidate(); };
    }

    public void SetLabel(string label)
    {
        _label = label;
        Invalidate();
    }

    public void SetSelected(bool selected)
    {
        _selected = selected;
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        e.Graphics.Clear(ThemeManager.CardBack);

        var rect = new Rectangle(1, 1, Width - 3, Height - 3);
        using var path = UiHelpers.CreateRoundedRect(rect, 10);
        var fill = _selected ? ThemeManager.NavActiveBack : (_hover ? ThemeManager.NavHoverBack : ThemeManager.CardBack);
        using var fillBrush = new SolidBrush(fill);
        e.Graphics.FillPath(fillBrush, path);

        using var borderPen = new Pen(_selected ? _swatchColor : ThemeManager.CardBorder, _selected ? 1.75f : 1f);
        e.Graphics.DrawPath(borderPen, path);

        // Small color swatch circle
        var dotRect = new Rectangle(14, (Height - 14) / 2, 14, 14);
        using var dotBrush = new SolidBrush(_swatchColor);
        e.Graphics.FillEllipse(dotBrush, dotRect);

        using var font = new Font("Segoe UI", 9.25F, _selected ? FontStyle.Bold : FontStyle.Regular);
        TextRenderer.DrawText(
            e.Graphics,
            _label,
            font,
            new Rectangle(36, 0, Width - 44, Height),
            _selected ? ThemeManager.TextPrimary : ThemeManager.TextPrimary,
            TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
    }
}
