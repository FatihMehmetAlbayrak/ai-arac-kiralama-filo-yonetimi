using AracKiralama.Entities.Enums;
using AracKiralama.UI.Forms;
using AracKiralama.UI.Infrastructure;
using DevExpress.XtraCharts;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;

namespace AracKiralama.UI.Views;

public sealed class DashboardView : XtraUserControl, IRefreshableView, IThemableView
{
    private readonly AppServices _services;
    private readonly Label _lblBreadcrumb, _lblTitle, _lblSub;
    private readonly TableLayoutPanel _root;
    private readonly TableLayoutPanel _cardsPanel;
    private readonly RoundedCardPanel _chartCard1, _chartCard2, _alertCard;
    private readonly Label _lblAlertTitle;
    private readonly ChartControl _chartDurum;
    private readonly ChartControl _chartSube;
    private readonly GridControl _gridUyarilar;
    private readonly GridView _viewUyarilar;
    private bool _compactCards;

    public DashboardView(AppServices services)
    {
        _services = services;

        var header = UiHelpers.CreatePageHeader(
            Localization.T("dash_breadcrumb"),
            Localization.T("dash_title"),
            Localization.T("dash_sub"),
            out _lblBreadcrumb, out _lblTitle, out _lblSub);

        _root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            RowCount = 3,
            ColumnCount = 1
        };
        _root.RowStyles.Add(new RowStyle(SizeType.Absolute, 96));
        _root.RowStyles.Add(new RowStyle(SizeType.Percent, 58));
        _root.RowStyles.Add(new RowStyle(SizeType.Percent, 42));

        _cardsPanel = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 4, RowCount = 1 };
        ConfigureCardsLayout(compact: false);

        var chartsPanel = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1 };
        chartsPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        chartsPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));

        _chartCard1 = new RoundedCardPanel { Dock = DockStyle.Fill, Margin = new Padding(5), Padding = new Padding(8) };
        _chartDurum = new ChartControl { Dock = DockStyle.Fill };
        _chartDurum.BorderOptions.Visibility = DevExpress.Utils.DefaultBoolean.False;
        _chartDurum.Titles.Add(new ChartTitle { Text = Localization.T("chart_status"), Font = new Font("Segoe UI", 10.5F, FontStyle.Bold) });
        _chartCard1.Controls.Add(_chartDurum);

        _chartCard2 = new RoundedCardPanel { Dock = DockStyle.Fill, Margin = new Padding(5), Padding = new Padding(8) };
        _chartSube = new ChartControl { Dock = DockStyle.Fill };
        _chartSube.BorderOptions.Visibility = DevExpress.Utils.DefaultBoolean.False;
        _chartSube.Titles.Add(new ChartTitle { Text = Localization.T("chart_branch"), Font = new Font("Segoe UI", 10.5F, FontStyle.Bold) });
        _chartCard2.Controls.Add(_chartSube);

        chartsPanel.Controls.Add(_chartCard1, 0, 0);
        chartsPanel.Controls.Add(_chartCard2, 1, 0);

        _alertCard = new RoundedCardPanel { Dock = DockStyle.Fill, Margin = new Padding(5), Padding = new Padding(12) };
        _lblAlertTitle = new Label
        {
            Text = Localization.T("alerts_title"),
            Font = new Font("Segoe UI", 10F, FontStyle.Bold),
            Dock = DockStyle.Top,
            Height = 26
        };
        _gridUyarilar = new GridControl();
        _viewUyarilar = new GridView(_gridUyarilar);
        _gridUyarilar.MainView = _viewUyarilar;
        UiHelpers.ConfigureGrid(_gridUyarilar, _viewUyarilar);
        _viewUyarilar.CustomDrawCell += (_, e) =>
        {
            if (e.RowHandle < 0 || e.Column.FieldName != "Tur") return;
            var val = e.CellValue?.ToString() ?? "";
            if (val == "Bakım")
                UiHelpers.DrawPillCell(e, val, ThemeManager.Warning, Color.White);
            else
                UiHelpers.DrawPillCell(e, val, ThemeManager.Danger, Color.White);
        };
        _alertCard.Controls.Add(_gridUyarilar);
        _alertCard.Controls.Add(_lblAlertTitle);

        _root.Controls.Add(_cardsPanel, 0, 0);
        _root.Controls.Add(chartsPanel, 0, 1);
        _root.Controls.Add(_alertCard, 0, 2);

        Controls.Add(_root);
        Controls.Add(header);

        Resize += (_, _) => HandleResponsiveLayout();
        Localization.LanguageChanged += ApplyLocalization;
        ApplyTheme();
    }

    private void HandleResponsiveLayout()
    {
        var shouldCompact = Width < 880;
        if (shouldCompact != _compactCards)
        {
            _compactCards = shouldCompact;
            ConfigureCardsLayout(_compactCards);
            RefreshData();
        }
    }

    private void ConfigureCardsLayout(bool compact)
    {
        _cardsPanel.SuspendLayout();
        _cardsPanel.ColumnStyles.Clear();
        _cardsPanel.RowStyles.Clear();

        if (compact)
        {
            _cardsPanel.ColumnCount = 2;
            _cardsPanel.RowCount = 2;
            _cardsPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            _cardsPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            _cardsPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
            _cardsPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
            _root.RowStyles[0].Height = 158;
        }
        else
        {
            _cardsPanel.ColumnCount = 4;
            _cardsPanel.RowCount = 1;
            for (int i = 0; i < 4; i++)
                _cardsPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
            _cardsPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            _root.RowStyles[0].Height = 96;
        }

        _cardsPanel.ResumeLayout(true);
    }

    public void ApplyLocalization()
    {
        _lblBreadcrumb.Text = Localization.T("dash_breadcrumb");
        _lblTitle.Text = Localization.T("dash_title");
        _lblSub.Text = Localization.T("dash_sub");
        _lblAlertTitle.Text = Localization.T("alerts_title");
        if (_chartDurum.Titles.Count > 0) _chartDurum.Titles[0].Text = Localization.T("chart_status");
        if (_chartSube.Titles.Count > 0) _chartSube.Titles[0].Text = Localization.T("chart_branch");
        RefreshData();
    }

    public void ApplyTheme()
    {
        BackColor = ThemeManager.CanvasBack;
        _lblBreadcrumb.ForeColor = ThemeManager.TextMuted;
        _lblTitle.ForeColor = ThemeManager.TextPrimary;
        _lblSub.ForeColor = ThemeManager.TextMuted;
        _lblAlertTitle.ForeColor = ThemeManager.TextPrimary;

        _chartDurum.BackColor = ThemeManager.CardBack;
        _chartSube.BackColor = ThemeManager.CardBack;
        if (_chartDurum.Titles.Count > 0) _chartDurum.Titles[0].TextColor = ThemeManager.TextPrimary;
        if (_chartSube.Titles.Count > 0) _chartSube.Titles[0].TextColor = ThemeManager.TextPrimary;

        UiHelpers.ApplyGridTheme(_viewUyarilar);
        _chartCard1.Invalidate();
        _chartCard2.Invalidate();
        _alertCard.Invalidate();
        RefreshData();
    }

    public void RefreshData()
    {
        var ozet = _services.Dashboard.OzetGetir();
        var musait = ozet.DurumDagilimi.GetValueOrDefault(AracDurumu.Musait);
        var kirada = ozet.DurumDagilimi.GetValueOrDefault(AracDurumu.Kirada);
        var bakimda = ozet.DurumDagilimi.GetValueOrDefault(AracDurumu.Bakimda);

        var c0 = UiHelpers.CreateKpiCard(Localization.T("kpi_total"), $"{ozet.ToplamArac}  ({musait})", ThemeManager.Primary);
        var c1 = UiHelpers.CreateKpiCard(Localization.T("kpi_active"), $"{kirada} / {bakimda}", ThemeManager.Warning);
        var c2 = UiHelpers.CreateKpiCard(Localization.T("kpi_revenue"), $"{ozet.ToplamKiraGeliri:N0} ₺", ThemeManager.Success);
        var c3 = UiHelpers.CreateKpiCard(Localization.T("kpi_maint"), $"{ozet.ToplamBakimMaliyeti:N0} ₺", ThemeManager.Danger);

        _cardsPanel.SuspendLayout();
        _cardsPanel.Controls.Clear();
        if (_compactCards)
        {
            _cardsPanel.Controls.Add(c0, 0, 0);
            _cardsPanel.Controls.Add(c1, 1, 0);
            _cardsPanel.Controls.Add(c2, 0, 1);
            _cardsPanel.Controls.Add(c3, 1, 1);
        }
        else
        {
            _cardsPanel.Controls.Add(c0, 0, 0);
            _cardsPanel.Controls.Add(c1, 1, 0);
            _cardsPanel.Controls.Add(c2, 2, 0);
            _cardsPanel.Controls.Add(c3, 3, 0);
        }
        _cardsPanel.ResumeLayout(true);

        _chartDurum.Series.Clear();
        var sDurum = new Series("Durum", ViewType.Doughnut);
        foreach (var kv in ozet.DurumDagilimi.Where(x => x.Value > 0))
            sDurum.Points.Add(new SeriesPoint(kv.Key.ToString(), kv.Value));
        sDurum.Label.TextPattern = "{A}: {V}";
        _chartDurum.Series.Add(sDurum);

        _chartSube.Series.Clear();
        var sSube = new Series("Araç Sayısı", ViewType.Bar);
        foreach (var kv in _services.Sube.SubeAracDagilimi())
            sSube.Points.Add(new SeriesPoint(kv.Key, kv.Value));
        _chartSube.Series.Add(sSube);
        _chartSube.Legend.Visibility = DevExpress.Utils.DefaultBoolean.False;

        var uyarilar = ozet.BakimYaklasanPlakalar
            .Select(x => new { Tur = "Bakım", Detay = x })
            .Concat(ozet.BelgesiYaklasanUyarilar.Select(x => new { Tur = "Belge", Detay = x }))
            .ToList();
        _gridUyarilar.DataSource = uyarilar;
        _viewUyarilar.BestFitColumns();
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
            Localization.LanguageChanged -= ApplyLocalization;
        base.Dispose(disposing);
    }
}
