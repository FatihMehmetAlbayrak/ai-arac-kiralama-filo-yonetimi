using AracKiralama.Entities.Models;
using AracKiralama.UI.Forms;
using AracKiralama.UI.Infrastructure;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;

namespace AracKiralama.UI.Views;

public sealed class SubelerView : XtraUserControl, IRefreshableView, IThemableView
{
    private readonly AppServices _services;
    private readonly Label _lblBreadcrumb, _lblTitle, _lblSub;
    private readonly RoundedCardPanel _card;
    private readonly Panel _toolbar;
    private readonly GridControl _grid;
    private readonly GridView _view;

    public SubelerView(AppServices services)
    {
        _services = services;
        var header = UiHelpers.CreatePageHeader("Yönetim Menüsü  ›  Şubeler", "Şubeler", "Şube bilgilerini ve şube bazlı araç sayılarını yönetin.", out _lblBreadcrumb, out _lblTitle, out _lblSub);
        _card = UiHelpers.CreateCardPanel();
        _toolbar = new Panel { Dock = DockStyle.Top, Height = 48, Padding = new Padding(0, 0, 0, 10) };

        var left = new FlowLayoutPanel { Dock = DockStyle.Left, AutoSize = true, WrapContents = false };
        var btnEkle = UiHelpers.CreatePrimaryButton("+ Yeni Şube", 124);
        btnEkle.Click += (_, _) => YeniSube();
        var btnSil = UiHelpers.CreateOutlineButton("Sil", 78, danger: true);
        btnSil.Click += (_, _) => SubeSil();
        left.Controls.AddRange([btnEkle, btnSil]);
        _toolbar.Controls.Add(left);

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
        var dagilim = _services.Sube.SubeAracDagilimi();
        _grid.DataSource = _services.Sube.TumunuGetir()
            .Select(s => new
            {
                s.Id,
                s.SubeAdi,
                s.Sehir,
                s.Telefon,
                AracSayisi = dagilim.GetValueOrDefault($"{s.SubeAdi} ({s.Sehir})")
            }).ToList();
        _view.BestFitColumns();
    }

    private void YeniSube()
    {
        using var dlg = new XtraForm
        {
            Text = "Yeni Şube Ekle", StartPosition = FormStartPosition.CenterParent,
            FormBorderStyle = FormBorderStyle.FixedDialog, MaximizeBox = false, MinimizeBox = false,
            ClientSize = new Size(360, 200)
        };
        var txtAd = new TextEdit { Location = new Point(120, 22), Width = 215 };
        var txtSehir = new TextEdit { Location = new Point(120, 58), Width = 215 };
        var txtTel = new TextEdit { Location = new Point(120, 94), Width = 215 };
        var btnOk = new SimpleButton { Text = "Kaydet", Location = new Point(135, 145), Width = 100, DialogResult = DialogResult.OK };
        var btnCancel = new SimpleButton { Text = "İptal", Location = new Point(245, 145), Width = 90, DialogResult = DialogResult.Cancel };
        dlg.Controls.AddRange([
            new LabelControl { Text = "Şube Adı:", Location = new Point(20, 26) }, txtAd,
            new LabelControl { Text = "Şehir:", Location = new Point(20, 62) }, txtSehir,
            new LabelControl { Text = "Telefon:", Location = new Point(20, 98) }, txtTel,
            btnOk, btnCancel
        ]);
        if (dlg.ShowDialog(this) != DialogResult.OK) return;
        try { _services.Sube.Ekle(new Sube { SubeAdi = txtAd.Text, Sehir = txtSehir.Text.Trim(), Telefon = txtTel.Text.Trim() }); RefreshData(); }
        catch (Exception ex) { UiHelpers.ShowError(ex.Message); }
    }

    private void SubeSil()
    {
        var id = UiHelpers.GetSelectedIntId(_view);
        if (id is null) { UiHelpers.ShowInfo("Lütfen silinecek şubeyi seçin."); return; }
        if (!UiHelpers.Confirm("Seçili şubeyi silmek istediğinize emin misiniz?")) return;
        try { _services.Sube.Sil(id.Value); RefreshData(); }
        catch (Exception ex) { UiHelpers.ShowError(ex.Message); }
    }
}
