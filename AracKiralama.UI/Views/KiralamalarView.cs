using AracKiralama.Entities.Models;
using AracKiralama.UI.Forms;
using AracKiralama.UI.Infrastructure;
using AracKiralama.UI.Reports;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraReports.UI;

namespace AracKiralama.UI.Views;

public sealed class KiralamalarView : XtraUserControl, IRefreshableView, IThemableView
{
    private readonly AppServices _services;
    private readonly Label _lblBreadcrumb, _lblTitle, _lblSub;
    private readonly RoundedCardPanel _card;
    private readonly Panel _toolbar;
    private readonly GridControl _grid;
    private readonly GridView _view;

    public KiralamalarView(AppServices services)
    {
        _services = services;
        var header = UiHelpers.CreatePageHeader("Yönetim Menüsü  ›  Kiralamalar & Rezervasyon", "Kiralamalar & Rezervasyon", "İleri tarihli rezervasyon oluşturun, teslim süreçlerini ve PDF sözleşmelerini yönetin.", out _lblBreadcrumb, out _lblTitle, out _lblSub);
        _card = UiHelpers.CreateCardPanel();
        _toolbar = new Panel { Dock = DockStyle.Top, Height = 48, Padding = new Padding(0, 0, 0, 10) };

        var left = new FlowLayoutPanel { Dock = DockStyle.Left, AutoSize = true, WrapContents = false };
        var btnYeni = UiHelpers.CreatePrimaryButton("+ Yeni Kiralama", 136);
        btnYeni.Click += (_, _) => YeniKiralama();
        var btnTeslimEt = UiHelpers.CreateOutlineButton("Rezerv. Teslim Et", 132);
        btnTeslimEt.Click += (_, _) => RezervasyonTeslimEt();
        var btnTeslimAl = UiHelpers.CreateOutlineButton("Aracı Teslim Al", 122);
        btnTeslimAl.Click += (_, _) => AracTeslimAl();
        var btnIptal = UiHelpers.CreateOutlineButton("İptal Et", 82, danger: true);
        btnIptal.Click += (_, _) => IptalEt();
        left.Controls.AddRange([btnYeni, btnTeslimEt, btnTeslimAl, btnIptal]);

        var right = new FlowLayoutPanel { Dock = DockStyle.Right, AutoSize = true, WrapContents = false };
        var btnRapor = UiHelpers.CreateOutlineButton("Sözleşme PDF", 118);
        btnRapor.Click += (_, _) => SozlesmeGoster();
        var btnExcel = UiHelpers.CreateOutlineButton("Excel", 76);
        btnExcel.Click += (_, _) => UiHelpers.ExportGrid(_grid!, "kiralamalar.xlsx");
        right.Controls.AddRange([btnRapor, btnExcel]);
        _toolbar.Controls.Add(left);
        _toolbar.Controls.Add(right);

        _grid = new GridControl();
        _view = new GridView(_grid);
        _grid.MainView = _view;
        UiHelpers.ConfigureGrid(_grid, _view);
        _view.CustomDrawCell += (_, e) =>
        {
            if (e.RowHandle < 0 || e.Column.FieldName != "Durum") return;
            var d = e.CellValue?.ToString() ?? "";
            var (back, fore) = d switch
            {
                "Aktif" => (ThemeManager.Primary, Color.White),
                "Rezerve" => (ThemeManager.Purple, Color.White),
                "Tamamlandi" => (ThemeManager.IsDark ? Color.FromArgb(20, 83, 45) : Color.FromArgb(220, 252, 231), ThemeManager.IsDark ? Color.FromArgb(134, 239, 172) : Color.FromArgb(21, 128, 61)),
                _ => (ThemeManager.Danger, Color.White)
            };
            UiHelpers.DrawPillCell(e, d, back, fore);
        };

        _card.Controls.Add(_grid);
        _card.Controls.Add(_toolbar);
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
        _toolbar.BackColor = ThemeManager.CardBack;
        UiHelpers.RefreshButtonTheme(_toolbar);
        UiHelpers.ApplyGridTheme(_view);
        _card.Invalidate();
    }

    public void RefreshData()
    {
        _grid.DataSource = _services.Kiralama.ListeDtoGetir();
        _view.BestFitColumns();
    }

    private void YeniKiralama()
    {
        using var f = new KiralamaOlusturForm(_services);
        if (f.ShowDialog(this) == DialogResult.OK) RefreshData();
    }

    private void RezervasyonTeslimEt()
    {
        var id = UiHelpers.GetSelectedIntId(_view);
        if (id is null) { UiHelpers.ShowInfo("Lütfen rezervasyon seçin."); return; }
        try { _services.Kiralama.RezervasyonTeslimEt(id.Value); RefreshData(); UiHelpers.ShowInfo("Araç müşteriye teslim edildi."); }
        catch (Exception ex) { UiHelpers.ShowError(ex.Message); }
    }

    private void AracTeslimAl()
    {
        var id = UiHelpers.GetSelectedIntId(_view);
        if (id is null) { UiHelpers.ShowInfo("Lütfen aktif kiralama seçin."); return; }
        var kayit = _services.Kiralama.TumunuGetir().FirstOrDefault(k => k.Id == id.Value);
        if (kayit is null) return;

        using var f = new TeslimAlForm(_services, kayit);
        if (f.ShowDialog(this) == DialogResult.OK) RefreshData();
    }

    private void IptalEt()
    {
        var id = UiHelpers.GetSelectedIntId(_view);
        if (id is null) { UiHelpers.ShowInfo("Lütfen iptal edilecek kiralamayı seçin."); return; }
        if (!UiHelpers.Confirm("Seçili kiralamayı iptal etmek istediğinize emin misiniz?")) return;
        try { _services.Kiralama.IptalEt(id.Value); RefreshData(); }
        catch (Exception ex) { UiHelpers.ShowError(ex.Message); }
    }

    private void SozlesmeGoster()
    {
        var id = UiHelpers.GetSelectedIntId(_view);
        if (id is null) { UiHelpers.ShowInfo("Lütfen sözleşme raporu alınacak kiralamayı seçin."); return; }
        var kayit = _services.Kiralama.TumunuGetir().FirstOrDefault(k => k.Id == id.Value);
        if (kayit is null) return;

        var report = new KiraSozlesmesiReport(kayit);
        using var printTool = new ReportPrintTool(report);
        printTool.ShowPreviewDialog();
    }
}

public sealed class KiralamaOlusturForm : XtraForm
{
    private readonly AppServices _services;
    private readonly LookUpEdit _cmbArac, _cmbMusteri;
    private readonly DateEdit _dtBas, _dtBit;
    private readonly SpinEdit _spKmLimit;
    private readonly LabelControl _lblOnizleme;

    public KiralamaOlusturForm(AppServices services)
    {
        _services = services;
        Text = "Yeni Kiralama / İleri Tarihli Rezervasyon";
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(450, 310);

        int y = 18;
        LabelControl L(string t) => new() { Text = t, Location = new Point(22, y + 4) };

        _cmbArac = new LookUpEdit { Location = new Point(165, y), Width = 260 };
        var araclar = _services.Arac.TumunuGetir()
            .Select(a => new { a.Id, a.Plaka, MarkaModel = $"{a.Marka} {a.Model}", GunlukUcret = $"{a.GunlukBazUcret:N0} ₺" })
            .ToList();
        UiHelpers.ConfigureLookUp(_cmbArac, araclar, "Id", "Plaka", "Araç seçin...", 340,
            ("Plaka", "Plaka", 100),
            ("MarkaModel", "Marka / Model", 160),
            ("GunlukUcret", "Günlük", 80));
        _cmbArac.EditValue = araclar.FirstOrDefault()?.Id;
        Controls.AddRange([L("Araç:"), _cmbArac]); y += 34;

        _cmbMusteri = new LookUpEdit { Location = new Point(165, y), Width = 260 };
        var musteriler = _services.Musteri.TumunuGetir()
            .Select(m => new { m.Id, m.AdSoyad, m.Telefon })
            .ToList();
        UiHelpers.ConfigureLookUp(_cmbMusteri, musteriler, "Id", "AdSoyad", "Müşteri seçin...", 300,
            ("AdSoyad", "Ad Soyad", 180),
            ("Telefon", "Telefon", 120));
        _cmbMusteri.EditValue = musteriler.FirstOrDefault()?.Id;
        Controls.AddRange([L("Müşteri:"), _cmbMusteri]); y += 34;

        _dtBas = new DateEdit { Location = new Point(165, y), Width = 260, DateTime = DateTime.Today };
        Controls.AddRange([L("Başlangıç Tarihi:"), _dtBas]); y += 34;

        _dtBit = new DateEdit { Location = new Point(165, y), Width = 260, DateTime = DateTime.Today.AddDays(3) };
        Controls.AddRange([L("Bitiş Tarihi:"), _dtBit]); y += 34;

        _spKmLimit = new SpinEdit { Location = new Point(165, y), Width = 260, EditValue = 300 };
        _spKmLimit.Properties.MinValue = 50; _spKmLimit.Properties.MaxValue = 2000; _spKmLimit.Properties.IsFloatValue = false;
        Controls.AddRange([L("Günlük KM Limiti:"), _spKmLimit]); y += 38;

        _lblOnizleme = new LabelControl { Location = new Point(22, y), Width = 403, AutoSizeMode = LabelAutoSizeMode.Vertical };
        _lblOnizleme.Appearance.ForeColor = Color.FromArgb(30, 100, 180);
        _lblOnizleme.Appearance.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        Controls.Add(_lblOnizleme); y += 44;

        var btnSave = new SimpleButton { Text = "Oluştur", Location = new Point(220, y), Width = 105, Height = 32 };
        btnSave.Click += (_, _) => Kaydet();
        var btnCancel = new SimpleButton { Text = "İptal", Location = new Point(335, y), Width = 90, Height = 32, DialogResult = DialogResult.Cancel };
        Controls.AddRange([btnSave, btnCancel]);

        _cmbArac.EditValueChanged += (_, _) => GuncelleOnizleme();
        _dtBas.EditValueChanged += (_, _) => GuncelleOnizleme();
        _dtBit.EditValueChanged += (_, _) => GuncelleOnizleme();
        GuncelleOnizleme();
    }

    private void GuncelleOnizleme()
    {
        if (_cmbArac.EditValue is not int aracId) return;
        var arac = _services.Arac.IdIleGetir(aracId);
        var gun = (_dtBit.DateTime.Date - _dtBas.DateTime.Date).Days;
        if (arac is null || gun <= 0) { _lblOnizleme.Text = "Geçerli tarih aralığı seçin."; return; }
        var tur = _dtBas.DateTime.Date > DateTime.Today ? "Rezerve" : "Aktif Kiralama";
        _lblOnizleme.Text = $"[{tur}] {gun} gün | Kira: {arac.KiraHesapla(gun):N2} ₺ | Depozito: {arac.DepozitoHesapla():N2} ₺";
    }

    private void Kaydet()
    {
        try
        {
            if (_cmbArac.EditValue is not int aracId || _cmbMusteri.EditValue is not int musteriId)
                throw new InvalidOperationException("Lütfen araç ve müşteri seçin.");
            var userId = _services.AktifKullanici?.Id ?? throw new InvalidOperationException("Aktif kullanıcı yok.");
            var k = _services.Kiralama.KiralamaOlustur(aracId, musteriId, userId, _dtBas.DateTime, _dtBit.DateTime, Convert.ToInt32(_spKmLimit.Value));
            UiHelpers.ShowInfo($"Kayıt oluşturuldu (#{k.Id}) — Durum: {k.Durum}\nToplam: {k.ToplamTutar:N2} ₺ | Depozito: {k.Depozito:N2} ₺");
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex) { UiHelpers.ShowError(ex.Message); }
    }
}

public sealed class TeslimAlForm : XtraForm
{
    private readonly AppServices _services;
    private readonly Kiralama _kiralama;
    private readonly SpinEdit _spDonusKm, _spHasar;
    private readonly DateEdit _dtTeslim;
    private readonly MemoEdit _memoNot;

    public TeslimAlForm(AppServices services, Kiralama kiralama)
    {
        _services = services;
        _kiralama = kiralama;
        Text = $"Araç Teslim Al — #{kiralama.Id} ({kiralama.Arac?.Plaka})";
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(430, 290);

        int y = 18;
        LabelControl L(string t) => new() { Text = t, Location = new Point(22, y + 4) };
        _spDonusKm = new SpinEdit { Location = new Point(165, y), Width = 240, EditValue = kiralama.CikisKm + 200 };
        _spDonusKm.Properties.MinValue = kiralama.CikisKm; _spDonusKm.Properties.MaxValue = 2000000; _spDonusKm.Properties.IsFloatValue = false;
        Controls.AddRange([L($"Dönüş KM (≥{kiralama.CikisKm}):"), _spDonusKm]); y += 34;

        _dtTeslim = new DateEdit { Location = new Point(165, y), Width = 240, DateTime = DateTime.Today };
        Controls.AddRange([L("Teslim Tarihi:"), _dtTeslim]); y += 34;

        _spHasar = new SpinEdit { Location = new Point(165, y), Width = 240, EditValue = 0m };
        _spHasar.Properties.MinValue = 0; _spHasar.Properties.MaxValue = 500000;
        Controls.AddRange([L("Hasar Kesintisi (₺):"), _spHasar]); y += 34;

        _memoNot = new MemoEdit { Location = new Point(165, y), Width = 240, Height = 75 };
        Controls.AddRange([L("Hasar/Teslim Notu:"), _memoNot]); y += 90;

        var btnOk = new SimpleButton { Text = "Teslim Al", Location = new Point(195, y), Width = 105, Height = 32 };
        btnOk.Click += (_, _) => Kaydet();
        var btnCancel = new SimpleButton { Text = "İptal", Location = new Point(310, y), Width = 95, Height = 32, DialogResult = DialogResult.Cancel };
        Controls.AddRange([btnOk, btnCancel]);
    }

    private void Kaydet()
    {
        try
        {
            var r = _services.Kiralama.AracTeslimAl(_kiralama.Id, Convert.ToInt32(_spDonusKm.Value), _memoNot.Text, _dtTeslim.DateTime, _spHasar.Value);
            UiHelpers.ShowInfo($"Teslim alındı!\nKira: {r.ToplamTutar:N2} ₺\nGecikme: {r.GecikmeUcreti:N2} ₺\nKM Aşım: {r.KmAsimUcreti:N2} ₺\nHasar Kesintisi: {r.HasarKesintisi:N2} ₺\nGenel Toplam: {r.GenelToplam:N2} ₺");
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex) { UiHelpers.ShowError(ex.Message); }
    }
}
