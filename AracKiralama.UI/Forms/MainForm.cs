using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using AracKiralama.Entities.Enums;
using AracKiralama.UI.Infrastructure;
using AracKiralama.UI.Views;
using DevExpress.XtraEditors;

namespace AracKiralama.UI.Forms;

public sealed class MainForm : Form
{
    private readonly AppServices _services;
    private readonly Panel _topBar;
    private readonly Panel _topDivider;
    private readonly Label _lblCarGlyph;
    private readonly Label _topTitle;
    private readonly Button _btnThemeToggle;
    private readonly Button _btnMin, _btnMax, _btnClose;
    private readonly Panel _sidebar;
    private readonly Panel _brandBox;
    private readonly Label _lblBrandTitle, _lblBrandSub;
    private readonly Panel _sidebarDivider;
    private readonly Panel _profilePanel;
    private readonly Label _lblAvatar, _lblUserName, _lblUserRole;
    private readonly Panel _statusBar;
    private readonly Label _lblStatusUser, _lblStatusAi;
    private readonly Panel _contentCanvas;
    private readonly Dictionary<string, Func<XtraUserControl>> _viewFactories;
    private readonly Dictionary<string, XtraUserControl> _views = new();
    private readonly List<SidebarNavButton> _navButtons = new();
    private readonly List<(Label Label, string Key)> _sectionLabels = new();
    private string _activeKey = "dashboard";

    [DllImport("user32.dll")]
    private static extern bool ReleaseCapture();
    [DllImport("user32.dll")]
    private static extern IntPtr SendMessage(IntPtr hWnd, int msg, int wParam, int lParam);

    public MainForm(AppServices services)
    {
        _services = services;
        DoubleBuffered = true;
        FormBorderStyle = FormBorderStyle.None;
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(980, 650);
        Size = new Size(1440, 860);
        Padding = new Padding(2);
        Text = Localization.T("app_title");

        _viewFactories = new Dictionary<string, Func<XtraUserControl>>
        {
            ["dashboard"] = () => new DashboardView(_services),
            ["araclar"] = () => new AraclarView(_services),
            ["musteriler"] = () => new MusterilerView(_services),
            ["kiralamalar"] = () => new KiralamalarView(_services),
            ["odemeler"] = () => new OdemelerView(_services),
            ["bakim"] = () => new BakimVeBelgelerView(_services),
            ["subeler"] = () => new SubelerView(_services),
            ["kullanicilar"] = () => new KullanicilarView(_services),
            ["ai"] = () => new AiAsistanView(_services),
            ["settings"] = () => new SettingsView(_services)
        };

        // ---- TOP TITLE BAR (Soft neutral surface + 1px bottom divider) ----
        _topBar = new Panel { Dock = DockStyle.Top, Height = 44, BackColor = ThemeManager.HeaderBack };
        _topBar.MouseDown += TopBar_MouseDown;
        _topBar.DoubleClick += (_, _) => ToggleMaximize();

        _topDivider = new Panel { Dock = DockStyle.Bottom, Height = 1, BackColor = ThemeManager.CardBorder };
        _topBar.Controls.Add(_topDivider);

        _lblCarGlyph = new Label
        {
            Text = "🚗",
            Font = new Font("Segoe UI Emoji", 12F),
            ForeColor = ThemeManager.Primary,
            AutoSize = false,
            Size = new Size(44, 43),
            TextAlign = ContentAlignment.MiddleCenter,
            Dock = DockStyle.Left
        };
        _lblCarGlyph.MouseDown += TopBar_MouseDown;

        _topTitle = new Label
        {
            Text = Localization.T("app_title"),
            Font = new Font("Segoe UI", 9.75F, FontStyle.Bold),
            ForeColor = ThemeManager.HeaderFore,
            TextAlign = ContentAlignment.MiddleCenter,
            Dock = DockStyle.Fill,
            AutoEllipsis = true
        };
        _topTitle.MouseDown += TopBar_MouseDown;
        _topTitle.DoubleClick += (_, _) => ToggleMaximize();

        var rightControls = new FlowLayoutPanel
        {
            Dock = DockStyle.Right,
            AutoSize = true,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false,
            Padding = new Padding(0, 6, 6, 0),
            BackColor = Color.Transparent
        };

        _btnThemeToggle = new Button
        {
            Text = ThemeManager.IsDark ? Localization.T("theme_light") : Localization.T("theme_dark"),
            Height = 30,
            Width = 96,
            FlatStyle = FlatStyle.Flat,
            ForeColor = ThemeManager.HeaderFore,
            BackColor = ThemeManager.HeaderButtonBack,
            Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
            Cursor = Cursors.Hand,
            Margin = new Padding(0, 0, 8, 0)
        };
        _btnThemeToggle.FlatAppearance.BorderSize = 1;
        _btnThemeToggle.FlatAppearance.BorderColor = ThemeManager.CardBorder;
        _btnThemeToggle.Click += (_, _) => ThemeManager.Toggle();

        _btnMin = WindowCtrlButton("—", (_, _) => WindowState = FormWindowState.Minimized);
        _btnMax = WindowCtrlButton("□", (_, _) => ToggleMaximize());
        _btnClose = WindowCtrlButton("✕", (_, _) => Close(), isClose: true);

        rightControls.Controls.AddRange([_btnThemeToggle, _btnMin, _btnMax, _btnClose]);
        _topBar.Controls.Add(_topTitle);
        _topBar.Controls.Add(_lblCarGlyph);
        _topBar.Controls.Add(rightControls);

        // ---- LEFT SIDEBAR (compact so no scrollbar needed!) ----
        _sidebar = new Panel { Dock = DockStyle.Left, Width = 248, Padding = new Padding(0) };
        _sidebarDivider = new Panel { Dock = DockStyle.Right, Width = 1 };
        _sidebar.Controls.Add(_sidebarDivider);

        var brandPanel = new Panel { Dock = DockStyle.Top, Height = 72, Padding = new Padding(14, 14, 8, 8) };
        _brandBox = new Panel { Size = new Size(40, 40), Location = new Point(14, 16), BackColor = Color.Transparent };
        _brandBox.Paint += (_, e) =>
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using var path = UiHelpers.CreateRoundedRect(new Rectangle(0, 0, _brandBox.Width - 1, _brandBox.Height - 1), 10);
            using var brush = new SolidBrush(ThemeManager.Primary);
            e.Graphics.FillPath(brush, path);
            TextRenderer.DrawText(e.Graphics, "FA", new Font("Segoe UI", 11.5F, FontStyle.Bold), _brandBox.ClientRectangle, Color.White, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        };
        _lblBrandTitle = new Label
        {
            Text = "FiloAI",
            Font = new Font("Segoe UI", 13F, FontStyle.Bold),
            Location = new Point(62, 14),
            AutoSize = true
        };
        _lblBrandSub = new Label
        {
            Text = Localization.T("brand_sub").Replace("&", "&&"),
            Font = new Font("Segoe UI", 7.5F),
            Location = new Point(63, 38),
            Size = new Size(176, 18),
            AutoEllipsis = true
        };
        brandPanel.Controls.AddRange([_brandBox, _lblBrandTitle, _lblBrandSub]);

        var navScroll = new Panel { Dock = DockStyle.Fill, AutoScroll = true, Padding = new Padding(10, 0, 10, 6) };
        var navStack = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            Padding = new Padding(0)
        };

        void AddSection(string key)
        {
            var lbl = new Label
            {
                Text = Localization.T(key),
                Font = new Font("Segoe UI", 7.25F, FontStyle.Bold),
                AutoSize = false,
                Width = 220,
                Height = 20,
                Padding = new Padding(8, 6, 0, 0),
                Margin = new Padding(0, 4, 0, 1)
            };
            _sectionLabels.Add((lbl, key));
            navStack.Controls.Add(lbl);
        }

        void AddNav(string icon, string textKey, string routeKey, Action? customAction = null)
        {
            var btn = new SidebarNavButton(icon, textKey, routeKey);
            btn.Click += (_, _) =>
            {
                if (customAction is not null) customAction();
                else SayfaGoster(routeKey);
            };
            _navButtons.Add(btn);
            navStack.Controls.Add(btn);
        }

        AddSection("sec_general");
        AddNav("◷", "nav_dashboard", "dashboard");
        AddNav("↻", "nav_refresh", "_refresh", AktifViewYenile);

        AddSection("sec_mgmt");
        AddNav("🚘", "nav_fleet", "araclar");
        AddNav("👥", "nav_customers", "musteriler");
        AddNav("📅", "nav_rentals", "kiralamalar");
        AddNav("💳", "nav_payments", "odemeler");
        AddNav("🔧", "nav_maintenance", "bakim");
        AddNav("🏢", "nav_branches", "subeler");
        if (_services.AktifKullanici?.Rol == KullaniciRolu.Admin)
        {
            AddNav("👤", "nav_users", "kullanicilar");
        }

        AddSection("sec_ai");
        AddNav("✨", "nav_ai", "ai");

        AddSection("sec_system");
        AddNav("⚙", "nav_settings", "settings");

        navScroll.Controls.Add(navStack);

        // Profile snippet
        _profilePanel = new Panel { Dock = DockStyle.Bottom, Height = 58, Padding = new Padding(14, 8, 12, 8) };
        var initials = string.Concat((_services.AktifKullanici?.AdSoyad ?? "SY")
            .Split(' ', StringSplitOptions.RemoveEmptyEntries)
            .Take(2)
            .Select(w => char.ToUpperInvariant(w[0])));
        _lblAvatar = new Label
        {
            Text = initials,
            Size = new Size(34, 34),
            Location = new Point(14, 12),
            TextAlign = ContentAlignment.MiddleCenter,
            Font = new Font("Segoe UI", 9F, FontStyle.Bold),
            ForeColor = Color.White,
            BackColor = ThemeManager.Primary
        };
        _lblAvatar.Paint += (_, e) =>
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using var path = new GraphicsPath();
            path.AddEllipse(0, 0, _lblAvatar.Width - 1, _lblAvatar.Height - 1);
            _lblAvatar.Region = new Region(path);
        };
        _lblUserName = new Label
        {
            Text = $"{_services.AktifKullanici?.AdSoyad}",
            Font = new Font("Segoe UI", 8.75F, FontStyle.Bold),
            Location = new Point(56, 11),
            Size = new Size(180, 18),
            AutoEllipsis = true
        };
        _lblUserRole = new Label
        {
            Text = _services.AktifKullanici?.Rol.ToString() ?? "-",
            Font = new Font("Segoe UI", 7.75F),
            Location = new Point(56, 30),
            AutoSize = true
        };
        _profilePanel.Controls.AddRange([_lblAvatar, _lblUserName, _lblUserRole]);

        _sidebar.Controls.Add(navScroll);
        _sidebar.Controls.Add(brandPanel);
        _sidebar.Controls.Add(_profilePanel);

        // ---- BOTTOM STATUS BAR ----
        _statusBar = new Panel { Dock = DockStyle.Bottom, Height = 28, Padding = new Padding(14, 0, 14, 0) };
        _lblStatusUser = new Label { Font = new Font("Segoe UI", 8.25F), AutoSize = true, Location = new Point(14, 6) };
        _lblStatusAi = new Label { Font = new Font("Segoe UI", 8.25F), AutoSize = true, Location = new Point(280, 6) };
        _statusBar.Controls.AddRange([_lblStatusUser, _lblStatusAi]);

        // ---- CONTENT CANVAS ----
        _contentCanvas = new Panel { Dock = DockStyle.Fill, Padding = new Padding(20, 14, 20, 14) };

        Controls.Add(_contentCanvas);
        Controls.Add(_sidebar);
        Controls.Add(_statusBar);
        Controls.Add(_topBar);

        ThemeManager.ThemeChanged += ApplyTheme;
        Localization.LanguageChanged += ApplyLocalization;

        ApplyLocalization();
        ApplyTheme();
        SayfaGoster("dashboard");
    }

    private static Button WindowCtrlButton(string glyph, EventHandler onClick, bool isClose = false)
    {
        var btn = new Button
        {
            Text = glyph,
            Width = 36,
            Height = 30,
            FlatStyle = FlatStyle.Flat,
            ForeColor = Color.White,
            BackColor = Color.Transparent,
            Font = new Font("Segoe UI", 9.5F),
            Cursor = Cursors.Hand,
            Margin = new Padding(0)
        };
        btn.FlatAppearance.BorderSize = 0;
        btn.FlatAppearance.MouseOverBackColor = isClose ? Color.FromArgb(220, 38, 38) : Color.FromArgb(50, 255, 255, 255);
        btn.Click += onClick;
        return btn;
    }

    private void TopBar_MouseDown(object? sender, MouseEventArgs e)
    {
        if (e.Button == MouseButtons.Left)
        {
            ReleaseCapture();
            SendMessage(Handle, 0xA1, 0x2, 0);
        }
    }

    private void ToggleMaximize() =>
        WindowState = WindowState == FormWindowState.Maximized ? FormWindowState.Normal : FormWindowState.Maximized;

    private void ApplyLocalization()
    {
        Text = Localization.T("app_title");
        _topTitle.Text = Localization.T("app_title");
        _lblBrandSub.Text = Localization.T("brand_sub").Replace("&", "&&");
        _btnThemeToggle.Text = ThemeManager.IsDark ? Localization.T("theme_light") : Localization.T("theme_dark");
        _lblStatusUser.Text = $"●  {Localization.T("status_user")}: {_services.AktifKullanici?.AdSoyad} ({_services.AktifKullanici?.Rol})";
        _lblStatusAi.Text = _services.Ai.YapilandirildiMi
            ? $"✓  {Localization.T("status_ai_ready")}"
            : $"ⓘ  {Localization.T("status_ai_missing")}";

        foreach (var (lbl, key) in _sectionLabels)
            lbl.Text = Localization.T(key);
        foreach (var btn in _navButtons)
            btn.UpdateText();
    }

    private void ApplyTheme()
    {
        BackColor = ThemeManager.CanvasBack;
        _topBar.BackColor = ThemeManager.HeaderBack;
        _topDivider.BackColor = ThemeManager.CardBorder;
        _topTitle.ForeColor = ThemeManager.HeaderFore;
        _lblCarGlyph.ForeColor = ThemeManager.Primary;

        _btnThemeToggle.Text = ThemeManager.IsDark ? Localization.T("theme_light") : Localization.T("theme_dark");
        _btnThemeToggle.ForeColor = ThemeManager.HeaderFore;
        _btnThemeToggle.BackColor = ThemeManager.HeaderButtonBack;
        _btnThemeToggle.FlatAppearance.BorderColor = ThemeManager.CardBorder;

        _btnMin.ForeColor = ThemeManager.HeaderFore;
        _btnMin.FlatAppearance.MouseOverBackColor = ThemeManager.NavHoverBack;
        _btnMax.ForeColor = ThemeManager.HeaderFore;
        _btnMax.FlatAppearance.MouseOverBackColor = ThemeManager.NavHoverBack;
        _btnClose.ForeColor = ThemeManager.HeaderFore;

        _sidebar.BackColor = ThemeManager.SidebarBack;
        _sidebarDivider.BackColor = ThemeManager.CardBorder;
        _brandBox.Invalidate();
        _lblAvatar.BackColor = ThemeManager.Primary;
        _lblBrandTitle.ForeColor = ThemeManager.TextPrimary;
        _lblBrandSub.ForeColor = ThemeManager.TextMuted;
        _profilePanel.BackColor = ThemeManager.SidebarBack;
        _lblUserName.ForeColor = ThemeManager.TextPrimary;
        _lblUserRole.ForeColor = ThemeManager.TextMuted;

        _statusBar.BackColor = ThemeManager.StatusBack;
        _lblStatusUser.ForeColor = ThemeManager.Success;
        _lblStatusAi.ForeColor = _services.Ai.YapilandirildiMi ? ThemeManager.Success : ThemeManager.Warning;

        _contentCanvas.BackColor = ThemeManager.CanvasBack;

        foreach (var (lbl, _) in _sectionLabels)
            lbl.ForeColor = ThemeManager.TextMuted;

        foreach (var btn in _navButtons)
            btn.UpdateState(btn.Key == _activeKey && btn.Key != "_refresh");

        foreach (var view in _views.Values)
        {
            if (view is IThemableView themable)
                themable.ApplyTheme();
        }
    }

    private void SayfaGoster(string key)
    {
        if (!_viewFactories.TryGetValue(key, out var factory)) return;
        _activeKey = key;

        if (!_views.TryGetValue(key, out var view))
        {
            view = factory();
            view.Dock = DockStyle.Fill;
            _views[key] = view;
        }

        _contentCanvas.Controls.Clear();
        _contentCanvas.Controls.Add(view);

        foreach (var btn in _navButtons)
            btn.UpdateState(btn.Key == _activeKey);

        if (view is IThemableView themable)
            themable.ApplyTheme();
        if (view is IRefreshableView refreshable)
            refreshable.RefreshData();
    }

    private void AktifViewYenile()
    {
        if (_contentCanvas.Controls.Count > 0 && _contentCanvas.Controls[0] is IRefreshableView refreshable)
            refreshable.RefreshData();
    }

    protected override void WndProc(ref Message m)
    {
        const int WM_NCHITTEST = 0x84;
        const int HTLEFT = 10, HTRIGHT = 11, HTTOP = 12, HTTOPLEFT = 13,
                  HTTOPRIGHT = 14, HTBOTTOM = 15, HTBOTTOMLEFT = 16, HTBOTTOMRIGHT = 17;
        const int grip = 6;

        base.WndProc(ref m);

        if (m.Msg == WM_NCHITTEST && WindowState == FormWindowState.Normal)
        {
            var pt = PointToClient(new Point(m.LParam.ToInt32()));
            bool left = pt.X <= grip;
            bool right = pt.X >= ClientSize.Width - grip;
            bool top = pt.Y <= grip;
            bool bottom = pt.Y >= ClientSize.Height - grip;

            if (left && top) m.Result = (IntPtr)HTTOPLEFT;
            else if (right && top) m.Result = (IntPtr)HTTOPRIGHT;
            else if (left && bottom) m.Result = (IntPtr)HTBOTTOMLEFT;
            else if (right && bottom) m.Result = (IntPtr)HTBOTTOMRIGHT;
            else if (left) m.Result = (IntPtr)HTLEFT;
            else if (right) m.Result = (IntPtr)HTRIGHT;
            else if (top) m.Result = (IntPtr)HTTOP;
            else if (bottom) m.Result = (IntPtr)HTBOTTOM;
        }
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            ThemeManager.ThemeChanged -= ApplyTheme;
            Localization.LanguageChanged -= ApplyLocalization;
        }
        base.Dispose(disposing);
    }
}

public interface IRefreshableView
{
    void RefreshData();
}

public interface IThemableView
{
    void ApplyTheme();
}

internal sealed class SidebarNavButton : Control
{
    public string Key { get; }
    private readonly string _icon;
    private readonly string _textKey;
    private string _label;
    private bool _active;
    private bool _hover;

    public SidebarNavButton(string icon, string textKey, string key)
    {
        Key = key;
        _icon = icon;
        _textKey = textKey;
        _label = Localization.T(textKey);
        DoubleBuffered = true;
        Size = new Size(222, 32);
        Margin = new Padding(0, 1, 0, 1);
        Cursor = Cursors.Hand;

        MouseEnter += (_, _) => { _hover = true; Invalidate(); };
        MouseLeave += (_, _) => { _hover = false; Invalidate(); };
    }

    public void UpdateText()
    {
        _label = Localization.T(_textKey);
        Invalidate();
    }

    public void UpdateState(bool active)
    {
        _active = active;
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        e.Graphics.Clear(ThemeManager.SidebarBack);

        if (_active || _hover)
        {
            var rect = new Rectangle(0, 1, Width - 1, Height - 3);
            using var path = UiHelpers.CreateRoundedRect(rect, 8);
            using var brush = new SolidBrush(_active ? ThemeManager.NavActiveBack : ThemeManager.NavHoverBack);
            e.Graphics.FillPath(brush, path);

            if (_active)
            {
                using var barBrush = new SolidBrush(ThemeManager.Primary);
                using var barPath = UiHelpers.CreateRoundedRect(new Rectangle(0, 6, 3, Height - 12), 1);
                e.Graphics.FillPath(barBrush, barPath);
            }
        }

        var fore = _active ? ThemeManager.NavActiveFore : ThemeManager.TextPrimary;
        using var iconFont = new Font("Segoe UI Symbol", 9.5F);
        using var textFont = new Font("Segoe UI", 9F, _active ? FontStyle.Bold : FontStyle.Regular);

        TextRenderer.DrawText(e.Graphics, _icon, iconFont, new Rectangle(8, 0, 26, Height), fore, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        TextRenderer.DrawText(e.Graphics, _label, textFont, new Rectangle(38, 0, Width - 42, Height), fore, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
    }
}
