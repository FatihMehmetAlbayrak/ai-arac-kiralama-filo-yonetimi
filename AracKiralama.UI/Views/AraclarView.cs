using AracKiralama.Business.Dtos;
using AracKiralama.Entities.Enums;
using AracKiralama.Entities.Models;
using AracKiralama.UI.Forms;
using AracKiralama.UI.Infrastructure;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;

namespace AracKiralama.UI.Views;

public sealed class AraclarView : XtraUserControl, IRefreshableView, IThemableView
{
    private readonly AppServices _services;
    private readonly Label _lblBreadcrumb, _lblTitle, _lblSub;
    private readonly RoundedCardPanel _card;
    private readonly Panel _toolbar;
    private readonly TextEdit _txtSearch;
    private readonly Label _lblFooter;
    private readonly GridControl _grid;
    private readonly GridView _view;
    private List<AracListDto> _allRows = [];

    public AraclarView(AppServices services)
    {
        _services = services;

        var header = UiHelpers.CreatePageHeader(
            "Yönetim Menüsü  ›  Araç Filosu",
            "Araç Filosu",
            "Tüm araçları görüntüleyin, yeni araç ekleyin, şube transferi yapın ve dışa aktarın.",
            out _lblBreadcrumb, out _lblTitle, out _lblSub);

        _card = UiHelpers.CreateCardPanel();
        _toolbar = new Panel { Dock = DockStyle.Top, Height = 48, Padding = new Padding(0, 0, 0, 10) };

        var left = new FlowLayoutPanel { Dock = DockStyle.Left, AutoSize = true, WrapContents = false };
        var btnEkle = UiHelpers.CreatePrimaryButton("+ Yeni Araç", 120);
        btnEkle.Click += (_, _) => YeniArac();
        var btnDuzenle = UiHelpers.CreateOutlineButton("Düzenle", 92);
        btnDuzenle.Click += (_, _) => AracDuzenle();
        var btnTransfer = UiHelpers.CreateOutlineButton("Şube Transferi", 122);
        btnTransfer.Click += (_, _) => SubeTransferi();
        var btnSil = UiHelpers.CreateOutlineButton("Sil", 74, danger: true);
        btnSil.Click += (_, _) => AracSil();
        left.Controls.AddRange([btnEkle, btnDuzenle, btnTransfer, btnSil]);

        var right = new FlowLayoutPanel { Dock = DockStyle.Right, AutoSize = true, WrapContents = false };
        _txtSearch = UiHelpers.CreateSearchBox("Plaka / marka ara...", 190);
        _txtSearch.EditValueChanged += (_, _) => ApplyFilter();
        var btnExcel = UiHelpers.CreateOutlineButton("Excel", 76);
        btnExcel.Click += (_, _) => UiHelpers.ExportGrid(_grid!, "arac_filosu.xlsx", false);
        var btnPdf = UiHelpers.CreateOutlineButton("PDF", 70);
        btnPdf.Click += (_, _) => UiHelpers.ExportGrid(_grid!, "arac_filosu.pdf", true);
        right.Controls.AddRange([_txtSearch, btnExcel, btnPdf]);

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
                "Musait" => (ThemeManager.IsDark ? Color.FromArgb(20, 83, 45) : Color.FromArgb(220, 252, 231), ThemeManager.IsDark ? Color.FromArgb(134, 239, 172) : Color.FromArgb(21, 128, 61)),
                "Kirada" => (ThemeManager.Primary, Color.White),
                "Bakimda" => (ThemeManager.Warning, Color.White),
                _ => (ThemeManager.Danger, Color.White)
            };
            UiHelpers.DrawPillCell(e, d, back, fore);
        };

        _lblFooter = new Label { Dock = DockStyle.Bottom, Height = 30, TextAlign = ContentAlignment.MiddleLeft, Font = new Font("Segoe UI", 8.75F) };

        _card.Controls.Add(_grid);
        _card.Controls.Add(_toolbar);
        _card.Controls.Add(_lblFooter);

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
        _lblFooter.ForeColor = ThemeManager.TextMuted;
        _lblFooter.BackColor = ThemeManager.CardBack;
        _toolbar.BackColor = ThemeManager.CardBack;
        UiHelpers.RefreshButtonTheme(_toolbar);
        UiHelpers.ApplyGridTheme(_view);
        _card.Invalidate();
    }

    public void RefreshData()
    {
        _allRows = _services.Arac.ListeDtoGetir();
        ApplyFilter();
    }

    private void ApplyFilter()
    {
        var q = _txtSearch.Text?.Trim() ?? "";
        var filtered = string.IsNullOrWhiteSpace(q)
            ? _allRows
            : _allRows.Where(a =>
                a.Plaka.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                a.MarkaModel.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                a.SubeAdi.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                a.Durum.Contains(q, StringComparison.OrdinalIgnoreCase)).ToList();

        _grid.DataSource = filtered;
        _view.BestFitColumns();
        _lblFooter.Text = filtered.Count == 0
            ? "0 araç gösteriliyor"
            : $"1-{filtered.Count} / {_allRows.Count} araç gösteriliyor";
    }

    private void YeniArac()
    {
        using var form = new AracEditForm(_services);
        if (form.ShowDialog(this) == DialogResult.OK)
            RefreshData();
    }

    private void AracDuzenle()
    {
        var id = UiHelpers.GetSelectedIntId(_view);
        if (id is null) { UiHelpers.ShowInfo("Lütfen düzenlenecek bir araç seçin."); return; }

        var arac = _services.Arac.IdIleGetir(id.Value);
        if (arac is null) return;

        using var form = new AracEditForm(_services, arac);
        if (form.ShowDialog(this) == DialogResult.OK)
            RefreshData();
    }

    private void SubeTransferi()
    {
        var id = UiHelpers.GetSelectedIntId(_view);
        if (id is null) { UiHelpers.ShowInfo("Lütfen transfer edilecek aracı seçin."); return; }

        using var dlg = new XtraForm
        {
            Text = "Şube Transferi",
            StartPosition = FormStartPosition.CenterParent,
            FormBorderStyle = FormBorderStyle.FixedDialog,
            MaximizeBox = false,
            MinimizeBox = false,
            ClientSize = new Size(340, 140)
        };
        var cmb = new LookUpEdit { Location = new Point(20, 42), Width = 300 };
        var subeler = _services.Sube.TumunuGetir()
            .Select(s => new { s.Id, s.SubeAdi, s.Sehir })
            .ToList();
        UiHelpers.ConfigureLookUp(cmb, subeler, "Id", "SubeAdi", "Şube seçin...", 300,
            ("SubeAdi", "Şube Adı", 190),
            ("Sehir", "Şehir", 110));
        var btnOk = new SimpleButton { Text = "Transfer Et", Location = new Point(120, 86), Width = 100, DialogResult = DialogResult.OK };
        var btnCancel = new SimpleButton { Text = "İptal", Location = new Point(230, 86), Width = 90, DialogResult = DialogResult.Cancel };
        dlg.Controls.AddRange([new LabelControl { Text = "Hedef Şube:", Location = new Point(20, 20) }, cmb, btnOk, btnCancel]);

        if (dlg.ShowDialog(this) != DialogResult.OK || cmb.EditValue is not int subeId) return;

        try
        {
            _services.Sube.AracTransferEt(id.Value, subeId);
            RefreshData();
            UiHelpers.ShowInfo("Araç hedef şubeye transfer edildi.");
        }
        catch (Exception ex)
        {
            UiHelpers.ShowError(ex.Message);
        }
    }

    private void AracSil()
    {
        var id = UiHelpers.GetSelectedIntId(_view);
        if (id is null) { UiHelpers.ShowInfo("Lütfen silinecek aracı seçin."); return; }
        if (!UiHelpers.Confirm("Seçili aracı silmek istediğinize emin misiniz?")) return;

        try
        {
            _services.Arac.Sil(id.Value);
            RefreshData();
        }
        catch (Exception ex)
        {
            UiHelpers.ShowError(ex.Message);
        }
    }
}

public sealed class AracEditForm : XtraForm
{
    private readonly AppServices _services;
    private readonly Arac? _existing;
    private readonly ComboBoxEdit _cmbTip;
    private readonly LookUpEdit _cmbSube;
    private readonly TextEdit _txtPlaka, _txtMarka, _txtModel;
    private readonly SpinEdit _spYil, _spUcret, _spKm, _spBakimKm;
    private readonly ComboBoxEdit _cmbYakit, _cmbVites, _cmbDurum;

    public AracEditForm(AppServices services, Arac? existing = null)
    {
        _services = services;
        _existing = existing;
        Text = existing is null ? "Yeni Araç Ekle" : $"Araç Düzenle ({existing.Plaka})";
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(460, 540);
        MinimumSize = new Size(460, 540);

        var bodyPanel = new Panel { Dock = DockStyle.Fill, AutoScroll = true };
        var footerPanel = new Panel { Dock = DockStyle.Bottom, Height = 58, Padding = new Padding(12, 10, 22, 12) };

        int y = 18;
        LabelControl L(string t) => new() { Text = t, Location = new Point(22, y + 6) };

        _cmbTip = new ComboBoxEdit { Location = new Point(165, y), Width = 255 };
        _cmbTip.Properties.Items.AddRange(["Binek", "SUV", "Ticari", "Elektrikli"]);
        _cmbTip.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
        _cmbTip.EditValue = existing?.AracTipiAdi ?? "Binek";
        _cmbTip.Enabled = existing is null;
        bodyPanel.Controls.AddRange([L("Araç Tipi:"), _cmbTip]); y += 38;

        _cmbSube = new LookUpEdit { Location = new Point(165, y), Width = 255 };
        var subeler = _services.Sube.TumunuGetir()
            .Select(s => new { s.Id, s.SubeAdi, s.Sehir })
            .ToList();
        UiHelpers.ConfigureLookUp(_cmbSube, subeler, "Id", "SubeAdi", "Şube seçin...", 280,
            ("SubeAdi", "Şube Adı", 175),
            ("Sehir", "Şehir", 105));
        _cmbSube.EditValue = existing?.SubeId ?? subeler.FirstOrDefault()?.Id;
        bodyPanel.Controls.AddRange([L("Şube:"), _cmbSube]); y += 38;

        _txtPlaka = new TextEdit { Location = new Point(165, y), Width = 255, Text = existing?.Plaka ?? "" };
        bodyPanel.Controls.AddRange([L("Plaka:"), _txtPlaka]); y += 38;

        _txtMarka = new TextEdit { Location = new Point(165, y), Width = 255, Text = existing?.Marka ?? "" };
        bodyPanel.Controls.AddRange([L("Marka:"), _txtMarka]); y += 38;

        _txtModel = new TextEdit { Location = new Point(165, y), Width = 255, Text = existing?.Model ?? "" };
        bodyPanel.Controls.AddRange([L("Model:"), _txtModel]); y += 38;

        _spYil = new SpinEdit { Location = new Point(165, y), Width = 255 };
        _spYil.Properties.MinValue = 1995; _spYil.Properties.MaxValue = DateTime.Now.Year + 1; _spYil.Properties.IsFloatValue = false;
        _spYil.Value = existing?.Yil ?? DateTime.Now.Year;
        bodyPanel.Controls.AddRange([L("Model Yılı:"), _spYil]); y += 38;

        _cmbYakit = new ComboBoxEdit { Location = new Point(165, y), Width = 255 };
        _cmbYakit.Properties.Items.AddRange(Enum.GetNames<YakitTuru>());
        _cmbYakit.EditValue = (existing?.YakitTuru ?? YakitTuru.Benzin).ToString();
        bodyPanel.Controls.AddRange([L("Yakıt Türü:"), _cmbYakit]); y += 38;

        _cmbVites = new ComboBoxEdit { Location = new Point(165, y), Width = 255 };
        _cmbVites.Properties.Items.AddRange(Enum.GetNames<VitesTuru>());
        _cmbVites.EditValue = (existing?.VitesTuru ?? VitesTuru.Otomatik).ToString();
        bodyPanel.Controls.AddRange([L("Vites Türü:"), _cmbVites]); y += 38;

        _spUcret = new SpinEdit { Location = new Point(165, y), Width = 255 };
        _spUcret.Properties.MinValue = 0; _spUcret.Properties.MaxValue = 100000;
        _spUcret.Value = existing?.GunlukBazUcret ?? 1500m;
        bodyPanel.Controls.AddRange([L("Günlük Ücret (₺):"), _spUcret]); y += 38;

        _spKm = new SpinEdit { Location = new Point(165, y), Width = 255 };
        _spKm.Properties.MinValue = 0; _spKm.Properties.MaxValue = 2000000; _spKm.Properties.IsFloatValue = false;
        _spKm.Value = existing?.GuncelKm ?? 0;
        bodyPanel.Controls.AddRange([L("Güncel KM:"), _spKm]); y += 38;

        _spBakimKm = new SpinEdit { Location = new Point(165, y), Width = 255 };
        _spBakimKm.Properties.MinValue = 0; _spBakimKm.Properties.MaxValue = 2000000; _spBakimKm.Properties.IsFloatValue = false;
        _spBakimKm.Value = existing?.SonrakiBakimKm ?? 15000;
        bodyPanel.Controls.AddRange([L("Sonraki Bakım KM:"), _spBakimKm]); y += 38;

        _cmbDurum = new ComboBoxEdit { Location = new Point(165, y), Width = 255 };
        _cmbDurum.Properties.Items.AddRange(Enum.GetNames<AracDurumu>());
        _cmbDurum.EditValue = (existing?.Durum ?? AracDurumu.Musait).ToString();
        bodyPanel.Controls.AddRange([L("Durum:"), _cmbDurum]);

        var btnSave = new SimpleButton { Text = "Kaydet", Width = 110, Height = 36, Anchor = AnchorStyles.Right | AnchorStyles.Bottom, Location = new Point(218, 11) };
        btnSave.Click += (_, _) => Kaydet();
        var btnCancel = new SimpleButton { Text = "İptal", Width = 100, Height = 36, Anchor = AnchorStyles.Right | AnchorStyles.Bottom, Location = new Point(338, 11), DialogResult = DialogResult.Cancel };
        footerPanel.Controls.AddRange([btnSave, btnCancel]);

        AcceptButton = btnSave;
        CancelButton = btnCancel;
        Controls.Add(bodyPanel);
        Controls.Add(footerPanel);
    }

    private void Kaydet()
    {
        try
        {
            if (_cmbSube.EditValue is not int subeId)
                throw new InvalidOperationException("Lütfen şube seçin.");

            Arac target = _existing ?? (_cmbTip.Text switch
            {
                "SUV" => new SUV { DortCekerMi = true },
                "Ticari" => new TicariArac { TasimaKapasitesiTon = 1.5 },
                "Elektrikli" => new ElektrikliArac { MenzilKm = 450, BataryaKapasitesiKwh = 75m },
                _ => new BinekArac { KapiSayisi = 4 }
            });

            target.SubeId = subeId;
            target.Plaka = _txtPlaka.Text;
            target.Marka = _txtMarka.Text.Trim();
            target.Model = _txtModel.Text.Trim();
            target.Yil = Convert.ToInt32(_spYil.Value);
            target.YakitTuru = Enum.Parse<YakitTuru>(_cmbYakit.Text);
            target.VitesTuru = Enum.Parse<VitesTuru>(_cmbVites.Text);
            target.GunlukBazUcret = _spUcret.Value;
            target.GuncelKm = Convert.ToInt32(_spKm.Value);
            target.SonrakiBakimKm = Convert.ToInt32(_spBakimKm.Value);
            target.Durum = Enum.Parse<AracDurumu>(_cmbDurum.Text);

            if (_existing is null)
                _services.Arac.Ekle(target);
            else
                _services.Arac.Guncelle(target);

            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            UiHelpers.ShowError(ex.Message);
        }
    }
}
