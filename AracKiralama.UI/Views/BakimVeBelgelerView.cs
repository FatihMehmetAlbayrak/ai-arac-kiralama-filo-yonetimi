using AracKiralama.Entities.Enums;
using AracKiralama.Entities.Models;
using AracKiralama.UI.Forms;
using AracKiralama.UI.Infrastructure;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraTab;

namespace AracKiralama.UI.Views;

public sealed class BakimVeBelgelerView : XtraUserControl, IRefreshableView, IThemableView
{
    private readonly AppServices _services;
    private readonly Label _lblBreadcrumb, _lblTitle, _lblSub;
    private readonly RoundedCardPanel _card;
    private readonly GridControl _gridBakim, _gridBelge;
    private readonly GridView _viewBakim, _viewBelge;

    public BakimVeBelgelerView(AppServices services)
    {
        _services = services;
        var header = UiHelpers.CreatePageHeader("Yönetim Menüsü  ›  Bakım & Belge Uyarıları", "Bakım & Belge Uyarıları", "Periyodik bakım süreçlerini, sigorta, kasko ve muayene bitişlerini takip edin.", out _lblBreadcrumb, out _lblTitle, out _lblSub);
        _card = UiHelpers.CreateCardPanel();

        var tabs = new XtraTabControl { Dock = DockStyle.Fill };

        // Bakım sekmesi
        var tabBakim = new XtraTabPage { Text = "Bakım Kayıtları" };
        var barBakim = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 46, Padding = new Padding(4, 6, 4, 4) };
        var btnBakimBaslat = UiHelpers.CreatePrimaryButton("+ Bakım Başlat", 132);
        btnBakimBaslat.Click += (_, _) => BakimBaslat();
        var btnBakimTamamla = UiHelpers.CreateOutlineButton("Bakım Tamamla", 128);
        btnBakimTamamla.Click += (_, _) => BakimTamamla();
        barBakim.Controls.AddRange([btnBakimBaslat, btnBakimTamamla]);

        _gridBakim = new GridControl();
        _viewBakim = new GridView(_gridBakim);
        _gridBakim.MainView = _viewBakim;
        UiHelpers.ConfigureGrid(_gridBakim, _viewBakim);
        tabBakim.Controls.Add(_gridBakim);
        tabBakim.Controls.Add(barBakim);

        // Belge uyarıları sekmesi
        var tabBelge = new XtraTabPage { Text = "Belge Uyarıları (Sigorta / Kasko / Muayene)" };
        var barBelge = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 46, Padding = new Padding(4, 6, 4, 4) };
        var btnBelgeEkle = UiHelpers.CreatePrimaryButton("+ Belge Ekle", 120);
        btnBelgeEkle.Click += (_, _) => BelgeEkle();
        var btnBelgeYenile = UiHelpers.CreateOutlineButton("1 Yıl Yenile", 118);
        btnBelgeYenile.Click += (_, _) => BelgeYenile();
        barBelge.Controls.AddRange([btnBelgeEkle, btnBelgeYenile]);

        _gridBelge = new GridControl();
        _viewBelge = new GridView(_gridBelge);
        _gridBelge.MainView = _viewBelge;
        UiHelpers.ConfigureGrid(_gridBelge, _viewBelge);
        _viewBelge.CustomDrawCell += (_, e) =>
        {
            if (e.RowHandle < 0 || e.Column.FieldName != "KalanGun") return;
            if (e.CellValue is int kalan)
            {
                if (kalan < 0) UiHelpers.DrawPillCell(e, $"{kalan} gün", ThemeManager.Danger, Color.White);
                else if (kalan <= 30) UiHelpers.DrawPillCell(e, $"{kalan} gün", ThemeManager.Warning, Color.White);
            }
        };
        tabBelge.Controls.Add(_gridBelge);
        tabBelge.Controls.Add(barBelge);

        tabs.TabPages.AddRange([tabBakim, tabBelge]);
        _card.Controls.Add(tabs);
        Controls.Add(_card);
        Controls.Add(header);
        ApplyTheme();
    }

    public void ApplyTheme()
    {
        BackColor = ThemeManager.CanvasBack;
        _lblBreadcrumb.ForeColor = ThemeManager.TextMuted;
        _lblTitle.ForeColor = ThemeManager.TextPrimary;
        _lblSub.ForeColor = ThemeManager.TextMuted;
        UiHelpers.RefreshButtonTheme(_card);
        UiHelpers.ApplyGridTheme(_viewBakim);
        UiHelpers.ApplyGridTheme(_viewBelge);
        _card.Invalidate();
    }

    public void RefreshData()
    {
        _gridBakim.DataSource = _services.Bakim.ListeDtoGetir();
        _viewBakim.BestFitColumns();
        _gridBelge.DataSource = _services.Belge.ListeDtoGetir();
        _viewBelge.BestFitColumns();
    }

    private void BakimBaslat()
    {
        using var dlg = new XtraForm
        {
            Text = "Bakım Başlat", StartPosition = FormStartPosition.CenterParent,
            FormBorderStyle = FormBorderStyle.FixedDialog, MaximizeBox = false, MinimizeBox = false,
            ClientSize = new Size(380, 235)
        };
        var cmbArac = new LookUpEdit { Location = new Point(135, 20), Width = 220 };
        var araclar = _services.Arac.TumunuGetir()
            .Select(a => new { a.Id, a.Plaka, MarkaModel = $"{a.Marka} {a.Model}" })
            .ToList();
        UiHelpers.ConfigureLookUp(cmbArac, araclar, "Id", "Plaka", "Araç seçin...", 280,
            ("Plaka", "Plaka", 105),
            ("MarkaModel", "Marka / Model", 175));
        cmbArac.EditValue = araclar.FirstOrDefault()?.Id;
        var cmbTur = new ComboBoxEdit { Location = new Point(135, 56), Width = 220 };
        cmbTur.Properties.Items.AddRange(Enum.GetNames<BakimIslemTuru>());
        cmbTur.EditValue = BakimIslemTuru.Periyodik.ToString();
        var txtServis = new TextEdit { Location = new Point(135, 92), Width = 220, Text = "Yetkili Servis" };
        var txtAciklama = new TextEdit { Location = new Point(135, 128), Width = 220 };
        var btnOk = new SimpleButton { Text = "Başlat", Location = new Point(155, 175), Width = 100, DialogResult = DialogResult.OK };
        var btnCancel = new SimpleButton { Text = "İptal", Location = new Point(265, 175), Width = 90, DialogResult = DialogResult.Cancel };
        dlg.Controls.AddRange([
            new LabelControl { Text = "Araç:", Location = new Point(20, 24) }, cmbArac,
            new LabelControl { Text = "İşlem Türü:", Location = new Point(20, 60) }, cmbTur,
            new LabelControl { Text = "Servis Adı:", Location = new Point(20, 96) }, txtServis,
            new LabelControl { Text = "Açıklama:", Location = new Point(20, 132) }, txtAciklama,
            btnOk, btnCancel
        ]);
        if (dlg.ShowDialog(this) != DialogResult.OK || cmbArac.EditValue is not int aracId) return;
        try { _services.Bakim.BakimBaslat(aracId, Enum.Parse<BakimIslemTuru>(cmbTur.Text), txtServis.Text, txtAciklama.Text); RefreshData(); }
        catch (Exception ex) { UiHelpers.ShowError(ex.Message); }
    }

    private void BakimTamamla()
    {
        var id = UiHelpers.GetSelectedIntId(_viewBakim);
        if (id is null) { UiHelpers.ShowInfo("Lütfen tamamlanacak bakım kaydını seçin."); return; }
        using var dlg = new XtraForm
        {
            Text = "Bakım Tamamla", StartPosition = FormStartPosition.CenterParent,
            FormBorderStyle = FormBorderStyle.FixedDialog, MaximizeBox = false, MinimizeBox = false,
            ClientSize = new Size(340, 145)
        };
        var spMaliyet = new SpinEdit { Location = new Point(135, 24), Width = 180, EditValue = 5000m };
        spMaliyet.Properties.MinValue = 0; spMaliyet.Properties.MaxValue = 500000;
        var btnOk = new SimpleButton { Text = "Tamamla", Location = new Point(115, 85), Width = 100, DialogResult = DialogResult.OK };
        var btnCancel = new SimpleButton { Text = "İptal", Location = new Point(225, 85), Width = 90, DialogResult = DialogResult.Cancel };
        dlg.Controls.AddRange([new LabelControl { Text = "Maliyet (₺):", Location = new Point(20, 28) }, spMaliyet, btnOk, btnCancel]);
        if (dlg.ShowDialog(this) != DialogResult.OK) return;
        try { _services.Bakim.BakimTamamla(id.Value, spMaliyet.Value); RefreshData(); }
        catch (Exception ex) { UiHelpers.ShowError(ex.Message); }
    }

    private void BelgeEkle()
    {
        using var dlg = new XtraForm
        {
            Text = "Belge Kaydı Ekle", StartPosition = FormStartPosition.CenterParent,
            FormBorderStyle = FormBorderStyle.FixedDialog, MaximizeBox = false, MinimizeBox = false,
            ClientSize = new Size(380, 225)
        };
        var cmbArac = new LookUpEdit { Location = new Point(135, 20), Width = 220 };
        var araclar = _services.Arac.TumunuGetir()
            .Select(a => new { a.Id, a.Plaka, MarkaModel = $"{a.Marka} {a.Model}" })
            .ToList();
        UiHelpers.ConfigureLookUp(cmbArac, araclar, "Id", "Plaka", "Araç seçin...", 280,
            ("Plaka", "Plaka", 105),
            ("MarkaModel", "Marka / Model", 175));
        cmbArac.EditValue = araclar.FirstOrDefault()?.Id;
        var cmbTip = new ComboBoxEdit { Location = new Point(135, 56), Width = 220 };
        cmbTip.Properties.Items.AddRange(Enum.GetNames<BelgeTipi>());
        cmbTip.EditValue = BelgeTipi.Kasko.ToString();
        var dtBitis = new DateEdit { Location = new Point(135, 92), Width = 220, DateTime = DateTime.Today.AddYears(1) };
        var spUcret = new SpinEdit { Location = new Point(135, 128), Width = 220, EditValue = 12000m };
        spUcret.Properties.MinValue = 0; spUcret.Properties.MaxValue = 500000;
        var btnOk = new SimpleButton { Text = "Kaydet", Location = new Point(155, 172), Width = 100, DialogResult = DialogResult.OK };
        var btnCancel = new SimpleButton { Text = "İptal", Location = new Point(265, 172), Width = 90, DialogResult = DialogResult.Cancel };
        dlg.Controls.AddRange([
            new LabelControl { Text = "Araç:", Location = new Point(20, 24) }, cmbArac,
            new LabelControl { Text = "Belge Tipi:", Location = new Point(20, 60) }, cmbTip,
            new LabelControl { Text = "Bitiş Tarihi:", Location = new Point(20, 96) }, dtBitis,
            new LabelControl { Text = "Ücret (₺):", Location = new Point(20, 132) }, spUcret,
            btnOk, btnCancel
        ]);
        if (dlg.ShowDialog(this) != DialogResult.OK || cmbArac.EditValue is not int aracId) return;
        try
        {
            _services.Belge.Ekle(new BelgeUyarisi
            {
                AracId = aracId,
                BelgeTipi = Enum.Parse<BelgeTipi>(cmbTip.Text),
                BaslangicTarihi = DateTime.Today,
                BitisTarihi = dtBitis.DateTime.Date,
                Ucret = spUcret.Value
            });
            RefreshData();
        }
        catch (Exception ex) { UiHelpers.ShowError(ex.Message); }
    }

    private void BelgeYenile()
    {
        var id = UiHelpers.GetSelectedIntId(_viewBelge);
        if (id is null) { UiHelpers.ShowInfo("Lütfen yenilenecek belgeyi seçin."); return; }
        using var dlg = new XtraForm
        {
            Text = "Belgeyi 1 Yıl Yenile", StartPosition = FormStartPosition.CenterParent,
            FormBorderStyle = FormBorderStyle.FixedDialog, MaximizeBox = false, MinimizeBox = false,
            ClientSize = new Size(340, 145)
        };
        var spUcret = new SpinEdit { Location = new Point(140, 24), Width = 175, EditValue = 10000m };
        spUcret.Properties.MinValue = 0; spUcret.Properties.MaxValue = 500000;
        var btnOk = new SimpleButton { Text = "Yenile", Location = new Point(115, 85), Width = 100, DialogResult = DialogResult.OK };
        var btnCancel = new SimpleButton { Text = "İptal", Location = new Point(225, 85), Width = 90, DialogResult = DialogResult.Cancel };
        dlg.Controls.AddRange([new LabelControl { Text = "Yeni Ücret (₺):", Location = new Point(20, 28) }, spUcret, btnOk, btnCancel]);
        if (dlg.ShowDialog(this) != DialogResult.OK) return;
        try { _services.Belge.Yenile(id.Value, DateTime.Today, DateTime.Today.AddYears(1), spUcret.Value); RefreshData(); }
        catch (Exception ex) { UiHelpers.ShowError(ex.Message); }
    }
}
