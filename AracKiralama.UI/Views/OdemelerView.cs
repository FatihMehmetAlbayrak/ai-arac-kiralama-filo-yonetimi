using AracKiralama.Entities.Enums;
using AracKiralama.UI.Forms;
using AracKiralama.UI.Infrastructure;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;

namespace AracKiralama.UI.Views;

public sealed class OdemelerView : XtraUserControl, IRefreshableView, IThemableView
{
    private readonly AppServices _services;
    private readonly Label _lblBreadcrumb, _lblTitle, _lblSub;
    private readonly RoundedCardPanel _card;
    private readonly Panel _toolbar;
    private readonly GridControl _grid;
    private readonly GridView _view;

    public OdemelerView(AppServices services)
    {
        _services = services;
        var header = UiHelpers.CreatePageHeader("Yönetim Menüsü  ›  Ödemeler & Depozito", "Ödemeler & Depozito", "Kira tahsilatlarını, gecikme/km ücretlerini ve depozito iadelerini takip edin.", out _lblBreadcrumb, out _lblTitle, out _lblSub);
        _card = UiHelpers.CreateCardPanel();
        _toolbar = new Panel { Dock = DockStyle.Top, Height = 48, Padding = new Padding(0, 0, 0, 10) };

        var left = new FlowLayoutPanel { Dock = DockStyle.Left, AutoSize = true, WrapContents = false };
        var btnAl = UiHelpers.CreatePrimaryButton("+ Ödeme Al", 122);
        btnAl.Click += (_, _) => OdemeAl();
        var btnIade = UiHelpers.CreateOutlineButton("Depozito İade", 122);
        btnIade.Click += (_, _) => DepozitoIade();
        left.Controls.AddRange([btnAl, btnIade]);

        var right = new FlowLayoutPanel { Dock = DockStyle.Right, AutoSize = true, WrapContents = false };
        var btnExcel = UiHelpers.CreateOutlineButton("Excel", 82);
        btnExcel.Click += (_, _) => UiHelpers.ExportGrid(_grid!, "odemeler.xlsx");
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
        _grid.DataSource = _services.Odeme.ListeDtoGetir();
        _view.BestFitColumns();
    }

    private void OdemeAl()
    {
        using var dlg = new XtraForm
        {
            Text = "Ödeme Al", StartPosition = FormStartPosition.CenterParent,
            FormBorderStyle = FormBorderStyle.FixedDialog, MaximizeBox = false, MinimizeBox = false,
            ClientSize = new Size(380, 235)
        };
        var cmbK = new LookUpEdit { Location = new Point(140, 20), Width = 215 };
        var kiralamalar = _services.Kiralama.ListeDtoGetir();
        UiHelpers.ConfigureLookUp(cmbK, kiralamalar, "Id", "Plaka", "Kiralama seçin...", 320,
            ("Plaka", "Plaka", 95),
            ("MusteriAdSoyad", "Müşteri", 140),
            ("Durum", "Durum", 85));
        cmbK.EditValue = kiralamalar.FirstOrDefault()?.Id;

        var spTutar = new SpinEdit { Location = new Point(140, 56), Width = 215, EditValue = 1000m };
        spTutar.Properties.MinValue = 1; spTutar.Properties.MaxValue = 1000000;
        var cmbYontem = new ComboBoxEdit { Location = new Point(140, 92), Width = 215 };
        cmbYontem.Properties.Items.AddRange(Enum.GetNames<OdemeYontemi>());
        cmbYontem.EditValue = OdemeYontemi.KrediKarti.ToString();
        var txtAciklama = new TextEdit { Location = new Point(140, 128), Width = 215, Text = "Kira tahsilatı" };

        var btnOk = new SimpleButton { Text = "Kaydet", Location = new Point(155, 175), Width = 100, DialogResult = DialogResult.OK };
        var btnCancel = new SimpleButton { Text = "İptal", Location = new Point(265, 175), Width = 90, DialogResult = DialogResult.Cancel };
        dlg.Controls.AddRange([
            new LabelControl { Text = "Kiralama:", Location = new Point(20, 24) }, cmbK,
            new LabelControl { Text = "Tutar (₺):", Location = new Point(20, 60) }, spTutar,
            new LabelControl { Text = "Yöntem:", Location = new Point(20, 96) }, cmbYontem,
            new LabelControl { Text = "Açıklama:", Location = new Point(20, 132) }, txtAciklama,
            btnOk, btnCancel
        ]);

        if (dlg.ShowDialog(this) != DialogResult.OK || cmbK.EditValue is not int kId) return;
        try
        {
            _services.Odeme.OdemeAl(kId, spTutar.Value, Enum.Parse<OdemeYontemi>(cmbYontem.Text), OdemeTipi.KiraOdemesi, txtAciklama.Text);
            RefreshData();
        }
        catch (Exception ex) { UiHelpers.ShowError(ex.Message); }
    }

    private void DepozitoIade()
    {
        using var dlg = new XtraForm
        {
            Text = "Depozito İadesi", StartPosition = FormStartPosition.CenterParent,
            FormBorderStyle = FormBorderStyle.FixedDialog, MaximizeBox = false, MinimizeBox = false,
            ClientSize = new Size(380, 195)
        };
        var cmbK = new LookUpEdit { Location = new Point(150, 20), Width = 205 };
        var kiralamalar = _services.Kiralama.ListeDtoGetir().Where(k => k.Durum == "Tamamlandi" && !k.DepozitoIadeEdildi).ToList();
        UiHelpers.ConfigureLookUp(cmbK, kiralamalar, "Id", "Plaka", "Kiralama seçin...", 320,
            ("Plaka", "Plaka", 95),
            ("MusteriAdSoyad", "Müşteri", 140),
            ("Durum", "Durum", 85));
        cmbK.EditValue = kiralamalar.FirstOrDefault()?.Id;

        var spKesinti = new SpinEdit { Location = new Point(150, 56), Width = 205, EditValue = 0m };
        spKesinti.Properties.MinValue = 0; spKesinti.Properties.MaxValue = 100000;
        var txtAciklama = new TextEdit { Location = new Point(150, 92), Width = 205, Text = "Depozito iadesi" };
        var btnOk = new SimpleButton { Text = "İade Et", Location = new Point(155, 138), Width = 100, DialogResult = DialogResult.OK };
        var btnCancel = new SimpleButton { Text = "İptal", Location = new Point(265, 138), Width = 90, DialogResult = DialogResult.Cancel };
        dlg.Controls.AddRange([
            new LabelControl { Text = "Kiralama:", Location = new Point(20, 24) }, cmbK,
            new LabelControl { Text = "Hasar Kesintisi (₺):", Location = new Point(20, 60) }, spKesinti,
            new LabelControl { Text = "Açıklama:", Location = new Point(20, 96) }, txtAciklama,
            btnOk, btnCancel
        ]);

        if (dlg.ShowDialog(this) != DialogResult.OK || cmbK.EditValue is not int kId) return;
        try
        {
            var iade = _services.Odeme.DepozitoIadeEt(kId, OdemeYontemi.Havale, spKesinti.Value, txtAciklama.Text);
            RefreshData();
            UiHelpers.ShowInfo(iade is null ? "Depozitonun tamamı hasar kesintisi olarak tutuldu." : $"İade edilen tutar: {iade.Tutar:N2} ₺");
        }
        catch (Exception ex) { UiHelpers.ShowError(ex.Message); }
    }
}
