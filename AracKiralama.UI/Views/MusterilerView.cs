using AracKiralama.Entities.Enums;
using AracKiralama.Entities.Models;
using AracKiralama.UI.Forms;
using AracKiralama.UI.Infrastructure;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.DXErrorProvider;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;

namespace AracKiralama.UI.Views;

public sealed class MusterilerView : XtraUserControl, IRefreshableView, IThemableView
{
    private readonly AppServices _services;
    private readonly Label _lblBreadcrumb, _lblTitle, _lblSub;
    private readonly RoundedCardPanel _card;
    private readonly Panel _toolbar;
    private readonly GridControl _grid;
    private readonly GridView _view;

    public MusterilerView(AppServices services)
    {
        _services = services;
        var header = UiHelpers.CreatePageHeader("Yönetim Menüsü  ›  Müşteriler", "Müşteriler", "Kayıtlı bireysel ve kurumsal müşterileri yönetin.", out _lblBreadcrumb, out _lblTitle, out _lblSub);
        _card = UiHelpers.CreateCardPanel();
        _toolbar = new Panel { Dock = DockStyle.Top, Height = 48, Padding = new Padding(0, 0, 0, 10) };

        var left = new FlowLayoutPanel { Dock = DockStyle.Left, AutoSize = true, WrapContents = false };
        var btnEkle = UiHelpers.CreatePrimaryButton("+ Yeni Müşteri", 136);
        btnEkle.Click += (_, _) => { using var f = new MusteriEditForm(_services); if (f.ShowDialog(this) == DialogResult.OK) RefreshData(); };
        var btnDuzenle = UiHelpers.CreateOutlineButton("Düzenle", 92);
        btnDuzenle.Click += (_, _) => MusteriDuzenle();
        var btnSil = UiHelpers.CreateOutlineButton("Sil", 78, danger: true);
        btnSil.Click += (_, _) => MusteriSil();
        left.Controls.AddRange([btnEkle, btnDuzenle, btnSil]);

        var right = new FlowLayoutPanel { Dock = DockStyle.Right, AutoSize = true, WrapContents = false };
        var btnExcel = UiHelpers.CreateOutlineButton("Excel", 82);
        btnExcel.Click += (_, _) => UiHelpers.ExportGrid(_grid!, "musteriler.xlsx");
        right.Controls.Add(btnExcel);
        _toolbar.Controls.Add(left);
        _toolbar.Controls.Add(right);

        _grid = new GridControl();
        _view = new GridView(_grid);
        _grid.MainView = _view;
        UiHelpers.ConfigureGrid(_grid, _view);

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
        _grid.DataSource = _services.Musteri.TumunuGetir()
            .Select(m => new
            {
                m.Id,
                m.AdSoyad,
                m.TcKimlikNo,
                m.Telefon,
                m.Email,
                m.EhliyetSinifi,
                m.EhliyetTarihi,
                Segment = m.MusteriSegmenti.ToString()
            }).ToList();
        _view.BestFitColumns();
    }

    private void MusteriDuzenle()
    {
        var id = UiHelpers.GetSelectedIntId(_view);
        if (id is null) { UiHelpers.ShowInfo("Lütfen düzenlenecek müşteriyi seçin."); return; }
        var musteri = _services.Musteri.TumunuGetir().FirstOrDefault(m => m.Id == id.Value);
        if (musteri is null) return;

        using var f = new MusteriEditForm(_services, musteri);
        if (f.ShowDialog(this) == DialogResult.OK) RefreshData();
    }

    private void MusteriSil()
    {
        var id = UiHelpers.GetSelectedIntId(_view);
        if (id is null) { UiHelpers.ShowInfo("Lütfen silinecek müşteriyi seçin."); return; }
        if (!UiHelpers.Confirm("Seçili müşteriyi silmek istediğinize emin misiniz?")) return;
        try { _services.Musteri.Sil(id.Value); RefreshData(); }
        catch (Exception ex) { UiHelpers.ShowError(ex.Message); }
    }
}

public sealed class MusteriEditForm : XtraForm
{
    private readonly AppServices _services;
    private readonly Musteri? _existing;
    private readonly DXErrorProvider _errorProvider = new();
    private readonly TextEdit _txtAd, _txtTc, _txtTel, _txtEmail, _txtSinif;
    private readonly DateEdit _dtEhliyet;
    private readonly ComboBoxEdit _cmbSegment;

    public MusteriEditForm(AppServices services, Musteri? existing = null)
    {
        _services = services;
        _existing = existing;
        Text = existing is null ? "Yeni Müşteri Ekle" : $"Müşteri Düzenle ({existing.AdSoyad})";
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(420, 320);

        int y = 18;
        LabelControl L(string t) => new() { Text = t, Location = new Point(22, y + 4) };
        _txtAd = new TextEdit { Location = new Point(155, y), Width = 240, Text = existing?.AdSoyad ?? "" }; Controls.AddRange([L("Ad Soyad:"), _txtAd]); y += 34;
        _txtTc = new TextEdit { Location = new Point(155, y), Width = 240, Text = existing?.TcKimlikNo ?? "" }; Controls.AddRange([L("TC Kimlik No:"), _txtTc]); y += 34;
        _txtTel = new TextEdit { Location = new Point(155, y), Width = 240, Text = existing?.Telefon ?? "" }; Controls.AddRange([L("Telefon:"), _txtTel]); y += 34;
        _txtEmail = new TextEdit { Location = new Point(155, y), Width = 240, Text = existing?.Email ?? "" }; Controls.AddRange([L("E-posta:"), _txtEmail]); y += 34;
        _txtSinif = new TextEdit { Location = new Point(155, y), Width = 240, Text = existing?.EhliyetSinifi ?? "B" }; Controls.AddRange([L("Ehliyet Sınıfı:"), _txtSinif]); y += 34;
        _dtEhliyet = new DateEdit { Location = new Point(155, y), Width = 240, DateTime = existing?.EhliyetTarihi ?? DateTime.Today.AddYears(-3) }; Controls.AddRange([L("Ehliyet Tarihi:"), _dtEhliyet]); y += 34;
        _cmbSegment = new ComboBoxEdit { Location = new Point(155, y), Width = 240 };
        _cmbSegment.Properties.Items.AddRange(Enum.GetNames<MusteriSegmenti>());
        _cmbSegment.EditValue = (existing?.MusteriSegmenti ?? MusteriSegmenti.Bireysel).ToString();
        Controls.AddRange([L("Segment:"), _cmbSegment]); y += 44;

        var btnSave = new SimpleButton { Text = "Kaydet", Location = new Point(195, y), Width = 100, Height = 32 };
        btnSave.Click += (_, _) => Kaydet();
        var btnCancel = new SimpleButton { Text = "İptal", Location = new Point(305, y), Width = 90, Height = 32, DialogResult = DialogResult.Cancel };
        Controls.AddRange([btnSave, btnCancel]);
    }

    private void Kaydet()
    {
        _errorProvider.ClearErrors();
        bool valid = true;
        if (string.IsNullOrWhiteSpace(_txtAd.Text)) { _errorProvider.SetError(_txtAd, "Ad soyad zorunludur."); valid = false; }
        if (_txtTc.Text.Trim().Length != 11 || !_txtTc.Text.Trim().All(char.IsDigit)) { _errorProvider.SetError(_txtTc, "11 haneli rakam olmalıdır."); valid = false; }
        if (!string.IsNullOrWhiteSpace(_txtEmail.Text) && !_txtEmail.Text.Contains('@')) { _errorProvider.SetError(_txtEmail, "Geçerli e-posta giriniz."); valid = false; }
        if (!valid) return;

        try
        {
            var target = _existing ?? new Musteri();
            target.AdSoyad = _txtAd.Text;
            target.TcKimlikNo = _txtTc.Text;
            target.Telefon = _txtTel.Text.Trim();
            target.Email = _txtEmail.Text;
            target.EhliyetSinifi = _txtSinif.Text.Trim();
            target.EhliyetTarihi = _dtEhliyet.DateTime.Date;
            target.MusteriSegmenti = Enum.Parse<MusteriSegmenti>(_cmbSegment.Text);

            if (_existing is null)
                _services.Musteri.Ekle(target);
            else
                _services.Musteri.Guncelle(target);

            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex) { UiHelpers.ShowError(ex.Message); }
    }
}
