using AracKiralama.Business.Dtos;
using AracKiralama.Entities.Enums;
using AracKiralama.UI.Forms;
using AracKiralama.UI.Infrastructure;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;

namespace AracKiralama.UI.Views;

public sealed class KullanicilarView : XtraUserControl, IRefreshableView, IThemableView
{
    private readonly AppServices _services;
    private readonly Label _lblBreadcrumb, _lblTitle, _lblSub;
    private readonly RoundedCardPanel _card;
    private readonly Panel _toolbar;
    private readonly TextEdit _txtSearch;
    private readonly Label _lblFooter;
    private readonly GridControl _grid;
    private readonly GridView _view;
    private List<KullaniciListDto> _allRows = [];

    public KullanicilarView(AppServices services)
    {
        _services = services;

        var header = UiHelpers.CreatePageHeader(
            "Yönetim Menüsü  ›  Kullanıcı Yönetimi",
            "Kullanıcı Yönetimi",
            "Sistem kullanıcılarını yönetin, yeni personel ekleyin ve yetkilendirmeleri düzenleyin.",
            out _lblBreadcrumb, out _lblTitle, out _lblSub);

        _card = UiHelpers.CreateCardPanel();

        // Action toolbar
        _toolbar = new Panel { Dock = DockStyle.Top, Height = 48, Padding = new Padding(0, 0, 0, 10) };
        var leftBtns = new FlowLayoutPanel { Dock = DockStyle.Left, AutoSize = true, WrapContents = false };
        var btnEkle = UiHelpers.CreatePrimaryButton("+ Yeni Kullanıcı", 142);
        btnEkle.Click += (_, _) => YeniKullanici();
        var btnSifre = UiHelpers.CreateOutlineButton("🔑 Parola Değiştir", 148);
        btnSifre.Click += (_, _) => ParolaDegistir();
        var btnSil = UiHelpers.CreateOutlineButton("🗑 Sil", 88, danger: true);
        btnSil.Click += (_, _) => KullaniciSil();
        leftBtns.Controls.AddRange([btnEkle, btnSifre, btnSil]);

        var rightTools = new FlowLayoutPanel { Dock = DockStyle.Right, AutoSize = true, WrapContents = false };
        _txtSearch = UiHelpers.CreateSearchBox("Kullanıcı ara...", 220);
        _txtSearch.EditValueChanged += (_, _) => ApplyFilter();
        var btnExport = UiHelpers.CreateOutlineButton("⤓ Excel", 92);
        btnExport.Click += (_, _) => UiHelpers.ExportGrid(_grid!, "kullanicilar.xlsx");
        rightTools.Controls.AddRange([_txtSearch, btnExport]);

        _toolbar.Controls.Add(leftBtns);
        _toolbar.Controls.Add(rightTools);

        // Modern Grid
        _grid = new GridControl();
        _view = new GridView(_grid);
        _grid.MainView = _view;
        UiHelpers.ConfigureGrid(_grid, _view);
        _view.CustomDrawCell += View_CustomDrawCell;

        _lblFooter = new Label
        {
            Dock = DockStyle.Bottom,
            Height = 32,
            TextAlign = ContentAlignment.MiddleLeft,
            Font = new Font("Segoe UI", 8.75F),
            Text = "0 kayıt gösteriliyor"
        };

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

    private void View_CustomDrawCell(object sender, DevExpress.XtraGrid.Views.Base.RowCellCustomDrawEventArgs e)
    {
        if (e.RowHandle < 0) return;
        var val = e.CellValue?.ToString() ?? "";

        if (e.Column.FieldName == "Rol")
        {
            var (back, fore) = val switch
            {
                "Admin" => (ThemeManager.Primary, Color.White),
                "Personel" => (ThemeManager.Teal, Color.White),
                _ => (ThemeManager.Purple, Color.White)
            };
            UiHelpers.DrawPillCell(e, val, back, fore);
        }
        else if (e.Column.FieldName == "Durum")
        {
            var back = ThemeManager.IsDark ? Color.FromArgb(20, 83, 45) : Color.FromArgb(220, 252, 231);
            var fore = ThemeManager.IsDark ? Color.FromArgb(134, 239, 172) : Color.FromArgb(21, 128, 61);
            UiHelpers.DrawPillCell(e, val, back, fore);
        }
    }

    public void RefreshData()
    {
        _allRows = _services.Kullanici.ListeDtoGetir();
        ApplyFilter();
    }

    private void ApplyFilter()
    {
        var q = _txtSearch.Text?.Trim() ?? "";
        var filtered = string.IsNullOrWhiteSpace(q)
            ? _allRows
            : _allRows.Where(u =>
                u.KullaniciAdi.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                u.AdSoyad.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                u.Rol.Contains(q, StringComparison.OrdinalIgnoreCase)).ToList();

        _grid.DataSource = filtered.Select(u => new
        {
            u.Id,
            u.KullaniciAdi,
            u.AdSoyad,
            u.Rol,
            Durum = "Aktif"
        }).ToList();

        _view.BestFitColumns();
        _lblFooter.Text = filtered.Count == 0
            ? "0 kayıt gösteriliyor"
            : $"1-{filtered.Count} / {_allRows.Count} kayıt gösteriliyor";
    }

    private void YeniKullanici()
    {
        using var dlg = new XtraForm
        {
            Text = "Yeni Kullanıcı Ekle", StartPosition = FormStartPosition.CenterParent,
            FormBorderStyle = FormBorderStyle.FixedDialog, MaximizeBox = false, MinimizeBox = false,
            ClientSize = new Size(380, 235)
        };
        var txtUser = new TextEdit { Location = new Point(140, 20), Width = 215 };
        var txtAd = new TextEdit { Location = new Point(140, 56), Width = 215 };
        var txtPass = new TextEdit { Location = new Point(140, 92), Width = 215 };
        txtPass.Properties.UseSystemPasswordChar = true;
        var cmbRol = new ComboBoxEdit { Location = new Point(140, 128), Width = 215 };
        cmbRol.Properties.Items.AddRange(Enum.GetNames<KullaniciRolu>());
        cmbRol.EditValue = KullaniciRolu.Personel.ToString();
        var btnOk = new SimpleButton { Text = "Kaydet", Location = new Point(155, 175), Width = 100, DialogResult = DialogResult.OK };
        var btnCancel = new SimpleButton { Text = "İptal", Location = new Point(265, 175), Width = 90, DialogResult = DialogResult.Cancel };
        dlg.Controls.AddRange([
            new LabelControl { Text = "Kullanıcı Adı:", Location = new Point(20, 24) }, txtUser,
            new LabelControl { Text = "Ad Soyad:", Location = new Point(20, 60) }, txtAd,
            new LabelControl { Text = "Parola:", Location = new Point(20, 96) }, txtPass,
            new LabelControl { Text = "Rol:", Location = new Point(20, 132) }, cmbRol,
            btnOk, btnCancel
        ]);
        if (dlg.ShowDialog(this) != DialogResult.OK) return;
        try { _services.Kullanici.KullaniciEkle(txtUser.Text, txtPass.Text, txtAd.Text, Enum.Parse<KullaniciRolu>(cmbRol.Text)); RefreshData(); }
        catch (Exception ex) { UiHelpers.ShowError(ex.Message); }
    }

    private void ParolaDegistir()
    {
        var id = UiHelpers.GetSelectedIntId(_view);
        if (id is null) { UiHelpers.ShowInfo("Lütfen kullanıcı seçin."); return; }
        using var dlg = new XtraForm
        {
            Text = "Parola Güncelle", StartPosition = FormStartPosition.CenterParent,
            FormBorderStyle = FormBorderStyle.FixedDialog, MaximizeBox = false, MinimizeBox = false,
            ClientSize = new Size(340, 140)
        };
        var txtPass = new TextEdit { Location = new Point(130, 24), Width = 185 };
        txtPass.Properties.UseSystemPasswordChar = true;
        var btnOk = new SimpleButton { Text = "Güncelle", Location = new Point(115, 82), Width = 100, DialogResult = DialogResult.OK };
        var btnCancel = new SimpleButton { Text = "İptal", Location = new Point(225, 82), Width = 90, DialogResult = DialogResult.Cancel };
        dlg.Controls.AddRange([new LabelControl { Text = "Yeni Parola:", Location = new Point(20, 28) }, txtPass, btnOk, btnCancel]);
        if (dlg.ShowDialog(this) != DialogResult.OK) return;
        try { _services.Kullanici.SifreGuncelle(id.Value, txtPass.Text); UiHelpers.ShowInfo("Parola güncellendi (PBKDF2)."); }
        catch (Exception ex) { UiHelpers.ShowError(ex.Message); }
    }

    private void KullaniciSil()
    {
        var id = UiHelpers.GetSelectedIntId(_view);
        if (id is null) { UiHelpers.ShowInfo("Lütfen silinecek kullanıcıyı seçin."); return; }
        if (!UiHelpers.Confirm("Seçili kullanıcıyı silmek istediğinize emin misiniz?")) return;
        try { _services.Kullanici.Sil(id.Value); RefreshData(); }
        catch (Exception ex) { UiHelpers.ShowError(ex.Message); }
    }
}
