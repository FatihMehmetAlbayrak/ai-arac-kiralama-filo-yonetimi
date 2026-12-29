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
    private readonly List<Label> _sectionLabels = new();
    private string _activeKey = "kullanicilar";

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
        MinimumSize = new Size(960, 640);
        Size = new Size(1440, 860);
        Text = "AI Destekli Araç Kiralama ve Filo Yönetim Sistemi";
        Padding = new Padding(2);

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
            ["ai"] = () => new AiAsistanView(_services)
        };

        // ---- TOP TITLE BAR (Deep Cobalt #2563EB) ----
        _topBar = new Panel { Dock = DockStyle.Top, Height = 44, BackColor = ThemeManager.HeaderBack };
        _topBar.MouseDown += TopBar_MouseDown;
        _topBar.DoubleClick += (_, _) => ToggleMaximize();

        var lblCarGlyph = new Label
        {
            Text = "🚗",
            Font = new Font("Segoe UI Emoji", 12F),
            ForeColor = Color.White,
            AutoSize = false,
            Size = new Size(44, 44),
            TextAlign = ContentAlignment.MiddleCenter,
            Dock = DockStyle.Left
        };
        lblCarGlyph.MouseDown += TopBar_MouseDown;

        _topTitle = new Label
        {
            Text = "AI Destekli Araç Kiralama ve Filo Yönetim Sistemi",
            Font = new Font("Segoe UI", 10F, FontStyle.Regular),
            ForeColor = Color.White,
            TextAlign = ContentAlignment.MiddleCenter,
            Dock = DockStyle.Fill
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
            Text = "🌙 Koyu Tema",
            Height = 30,
            Width = 112,
            FlatStyle = FlatStyle.Flat,
            ForeColor = Color.White,
            BackColor = Color.FromArgb(40, 255, 255, 255),
            Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
            Cursor = Cursors.Hand,
            Margin = new Padding(0, 0, 10, 0)
        };
        _btnThemeToggle.FlatAppearance.BorderSize = 1;
        _btnThemeToggle.FlatAppearance.BorderColor = Color.FromArgb(90, 255, 255, 255);
        _btnThemeToggle.Click += (_, _) => ThemeManager.Toggle();

        _btnMin = WindowCtrlButton("—", (_, _) => WindowState = FormWindowState.Minimized);
        _btnMax = WindowCtrlButton("□", (_, _) => ToggleMaximize());
        _btnClose = WindowCtrlButton("✕", (_, _) => Close(), isClose: true);

        rightControls.Controls.AddRange([_btnThemeToggle, _btnMin, _btnMax, _btnClose]);
        _topBar.Controls.Add(_topTitle);
        _topBar.Controls.Add(lblCarGlyph);
        _topBar.Controls.Add(rightControls);

        // ---- LEFT SIDEBAR ----
        _sidebar = new Panel { Dock = DockStyle.Left, Width = 248, Padding = new Padding(0) };
        _sidebarDivider = new Panel { Dock = DockStyle.Right, Width = 1 };
        _sidebar.Controls.Add(_sidebarDivider);

        // Brand header
        var brandPanel = new Panel { Dock = DockStyle.Top, Height = 80, Padding = new Padding(16, 16, 12, 12) };
        _brandBox = new Panel { Size = new Size(42, 42), Location = new Point(16, 18), BackColor = ThemeManager.Primary };
        _brandBox.Paint += (_, e) =>
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using var path = UiHelpers.CreateRoundedRect(new Rectangle(0, 0, _brandBox.Width - 1, _brandBox.Height - 1), 10);
            using var brush = new SolidBrush(ThemeManager.Primary);
            e.Graphics.FillPath(brush, path);
            TextRenderer.DrawText(e.Graphics, "FA", new Font("Segoe UI", 12F, FontStyle.Bold), _brandBox.ClientRectangle, Color.White, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        };
        _lblBrandTitle = new Label
        {
            Text = "FiloAI",
            Font = new Font("Segoe UI", 13.5F, FontStyle.Bold),
            Location = new Point(68, 16),
            AutoSize = true
        };
        _lblBrandSub = new Label
        {
            Text = "Araç Kiralama && Filo Yönetimi",
            Font = new Font("Segoe UI", 8F),
            Location = new Point(69, 41),
            AutoSize = true
        };
        brandPanel.Controls.AddRange([_brandBox, _lblBrandTitle, _lblBrandSub]);

        // Scrollable nav container
        var navScroll = new Panel { Dock = DockStyle.Fill, AutoScroll = true, Padding = new Padding(12, 4, 12, 10) };
        var navStack = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            Padding = new Padding(0)
        };

        void AddSection(string title)
        {
            var lbl = new Label
            {
                Text = title,
                Font = new Font("Segoe UI", 7.75F, FontStyle.Bold),
                AutoSize = false,
                Width = 216,
                Height = 26,
                Padding = new Padding(8, 10, 0, 0),
                Margin = new Padding(0, 6, 0, 2)
            };
            _sectionLabels.Add(lbl);
            navStack.Controls.Add(lbl);
        }

        void AddNav(string icon, string text, string key, Action? customAction = null)
        {
            var btn = new SidebarNavButton(icon, text, key);
            btn.Click += (_, _) =>
            {
                if (customAction is not null) customAction();
                else SayfaGoster(key);
            };
            _navButtons.Add(btn);
            navStack.Controls.Add(btn);
        }

        AddSection("GENEL");
        AddNav("◷", "Dashboard", "dashboard");
        AddNav("↻", "Yenile", "_refresh", AktifViewYenile);

        AddSection("YÖNETİM MENÜSÜ");
        AddNav("🚘", "Araç Filosu", "araclar");
        AddNav("👥", "Müşteriler", "musteriler");
        AddNav("📅", "Kiralamalar & Rezervasyon", "kiralamalar");
        AddNav("💳", "Ödemeler & Depozito", "odemeler");
        AddNav("🔧", "Bakım & Belge Uyarıları", "bakim");
        AddNav("🏢", "Şubeler", "subeler");
        if (_services.AktifKullanici?.Rol == KullaniciRolu.Admin)
        {
            AddNav("👤", "Kullanıcı Yönetimi", "kullanicilar");
        }

        AddSection("YAPAY ZEKA");
        AddNav("✨", "Gemini AI Asistanı", "ai");

        navScroll.Controls.Add(navStack);

        // Bottom sidebar profile snippet
        _profilePanel = new Panel { Dock = DockStyle.Bottom, Height = 64, Padding = new Padding(14, 10, 12, 10) };
        var initials = string.Concat((_services.AktifKullanici?.AdSoyad ?? "SY")
            .Split(' ', StringSplitOptions.RemoveEmptyEntries)
            .Take(2)
            .Select(w => char.ToUpperInvariant(w[0])));
        _lblAvatar = new Label
        {
            Text = initials,
            Size = new Size(36, 36),
            Location = new Point(14, 14),
            TextAlign = ContentAlignment.MiddleCenter,
            Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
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
            Text = $"{_services.AktifKullanici?.AdSoyad} ({_services.AktifKullanici?.Rol})",
            Font = new Font("Segoe UI", 9F, FontStyle.Bold),
            Location = new Point(58, 13),
            AutoSize = true
        };
        _lblUserRole = new Label
        {
            Text = _services.AktifKullanici?.Rol.ToString() ?? "-",
            Font = new Font("Segoe UI", 8F),
            Location = new Point(58, 33),
            AutoSize = true
        };
        _profilePanel.Controls.AddRange([_lblAvatar, _lblUserName, _lblUserRole]);

        _sidebar.Controls.Add(navScroll);
        _sidebar.Controls.Add(brandPanel);
        _sidebar.Controls.Add(_profilePanel);

        // ---- BOTTOM STATUS BAR ----
        _statusBar = new Panel { Dock = DockStyle.Bottom, Height = 30, Padding = new Padding(14, 0, 14, 0) };
        _lblStatusUser = new Label
        {
            Text = $"●  Kullanıcı: {_services.AktifKullanici?.AdSoyad} ({_services.AktifKullanici?.Rol})",
            Font = new Font("Segoe UI", 8.5F),
            AutoSize = true,
            Location = new Point(14, 7)
        };
        _lblStatusAi = new Label
        {
            Text = _services.Ai.YapilandirildiMi
                ? "✓  Gemini AI: Hazır"
                : "ⓘ  Gemini AI: API Anahtarı Bekleniyor (GEMINI_API_KEY veya appsettings.json)",
            Font = new Font("Segoe UI", 8.5F),
            AutoSize = true,
            Location = new Point(300, 7)
        };
        _statusBar.Controls.AddRange([_lblStatusUser, _lblStatusAi]);

        // ---- CONTENT CANVAS ----
        _contentCanvas = new Panel { Dock = DockStyle.Fill, Padding = new Padding(24, 18, 24, 18) };

        Controls.Add(_contentCanvas);
        Controls.Add(_sidebar);
        Controls.Add(_statusBar);
        Controls.Add(_topBar);

        ThemeManager.ThemeChanged += ApplyTheme;
        ApplyTheme();
        SayfaGoster("dashboard");
    }

    private static Button WindowCtrlButton(string glyph, EventHandler onClick, bool isClose = false)
    {
        var btn = new Button
        {
            Text = glyph,
            Width = 38,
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

    private void ApplyTheme()
    {
        BackColor = ThemeManager.CanvasBack;
        _topBar.BackColor = ThemeManager.HeaderBack;
        _btnThemeToggle.Text = ThemeManager.IsDark ? "☀ Açık Tema" : "🌙 Koyu Tema";

        _sidebar.BackColor = ThemeManager.SidebarBack;
        _sidebarDivider.BackColor = ThemeManager.CardBorder;
        _lblBrandTitle.ForeColor = ThemeManager.TextPrimary;
        _lblBrandSub.ForeColor = ThemeManager.TextMuted;
        _profilePanel.BackColor = ThemeManager.SidebarBack;
        _lblUserName.ForeColor = ThemeManager.TextPrimary;
        _lblUserRole.ForeColor = ThemeManager.TextMuted;

        _statusBar.BackColor = ThemeManager.StatusBack;
        _lblStatusUser.ForeColor = ThemeManager.Success;
        _lblStatusAi.ForeColor = _services.Ai.YapilandirildiMi ? ThemeManager.Success : ThemeManager.Warning;

        _contentCanvas.BackColor = ThemeManager.CanvasBack;

        foreach (var lbl in _sectionLabels)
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
            ThemeManager.ThemeChanged -= ApplyTheme;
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
    private readonly string _label;
    private bool _active;
    private bool _hover;

    public SidebarNavButton(string icon, string label, string key)
    {
        Key = key;
        _icon = icon;
        _label = label;
        DoubleBuffered = true;
        Size = new Size(218, 36);
        Margin = new Padding(0, 1, 0, 1);
        Cursor = Cursors.Hand;

        MouseEnter += (_, _) => { _hover = true; Invalidate(); };
        MouseLeave += (_, _) => { _hover = false; Invalidate(); };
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
        }

        var fore = _active ? ThemeManager.NavActiveFore : ThemeManager.TextPrimary;
        using var iconFont = new Font("Segoe UI Symbol", 10F);
        using var textFont = new Font("Segoe UI", 9.25F, _active ? FontStyle.Bold : FontStyle.Regular);

        TextRenderer.DrawText(e.Graphics, _icon, iconFont, new Rectangle(10, 0, 26, Height), fore, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        TextRenderer.DrawText(e.Graphics, _label, textFont, new Rectangle(40, 0, Width - 46, Height), fore, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
    }
}
