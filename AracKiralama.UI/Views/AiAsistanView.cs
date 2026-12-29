using AracKiralama.Entities.Enums;
using AracKiralama.UI.Forms;
using AracKiralama.UI.Infrastructure;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;

namespace AracKiralama.UI.Views;

public sealed class AiAsistanView : XtraUserControl, IRefreshableView, IThemableView
{
    private readonly AppServices _services;
    private readonly Label _lblBreadcrumb, _lblTitle, _lblSub;
    private readonly RoundedCardPanel _cardInput, _cardOut, _cardHist;
    private readonly MemoEdit _memoPrompt;
    private readonly MemoEdit _memoResponse;
    private readonly GridControl _gridHistory;
    private readonly GridView _viewHistory;
    private readonly Label _lblStatus;

    public AiAsistanView(AppServices services)
    {
        _services = services;

        var header = UiHelpers.CreatePageHeader("Yapay Zeka  ›  Gemini AI Asistanı", "Gemini AI Asistanı", "Doğal dille araç önerisi alın, filo sağlık analizi üretin ve hasar notlarını özetleyin.", out _lblBreadcrumb, out _lblTitle, out _lblSub);

        var root = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 3, ColumnCount = 1 };
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 165));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 48));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 52));

        _cardInput = new RoundedCardPanel { Dock = DockStyle.Fill, Margin = new Padding(0, 0, 0, 10), Padding = new Padding(14) };
        _memoPrompt = new MemoEdit
        {
            Dock = DockStyle.Fill,
            Text = "4 kişilik aile için geniş bagajlı, ekonomik ve otomatik vites bir araç önerir misin?"
        };
        var bar = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 44, WrapContents = false, Padding = new Padding(0, 8, 0, 0) };
        var btnOner = UiHelpers.CreatePrimaryButton("✦ Araç Öner", 130);
        btnOner.Click += async (_, _) => await CalistirAsync(AiOzellikTipi.Oneri);
        var btnAnaliz = UiHelpers.CreateOutlineButton("Filo Sağlık Analizi", 156);
        btnAnaliz.Click += async (_, _) => await CalistirAsync(AiOzellikTipi.FiloAnalizi);
        var btnOzet = UiHelpers.CreateOutlineButton("Hasar Notu Özetle", 164);
        btnOzet.Click += async (_, _) => await CalistirAsync(AiOzellikTipi.Ozet);
        _lblStatus = new Label
        {
            Text = _services.Ai.YapilandirildiMi ? "● Gemini API Hazır" : "ⓘ API anahtarı bekleniyor",
            AutoSize = true,
            Font = new Font("Segoe UI", 8.75F),
            Margin = new Padding(12, 10, 4, 4)
        };
        bar.Controls.AddRange([btnOner, btnAnaliz, btnOzet, _lblStatus]);
        _cardInput.Controls.Add(_memoPrompt);
        _cardInput.Controls.Add(bar);

        _cardOut = new RoundedCardPanel { Dock = DockStyle.Fill, Margin = new Padding(0, 0, 0, 10), Padding = new Padding(14) };
        _memoResponse = new MemoEdit { Dock = DockStyle.Fill, Properties = { ReadOnly = true } };
        _cardOut.Controls.Add(_memoResponse);

        _cardHist = new RoundedCardPanel { Dock = DockStyle.Fill, Padding = new Padding(14) };
        _gridHistory = new GridControl();
        _viewHistory = new GridView(_gridHistory);
        _gridHistory.MainView = _viewHistory;
        UiHelpers.ConfigureGrid(_gridHistory, _viewHistory);
        _cardHist.Controls.Add(_gridHistory);

        root.Controls.Add(_cardInput, 0, 0);
        root.Controls.Add(_cardOut, 0, 1);
        root.Controls.Add(_cardHist, 0, 2);
        Controls.Add(root);
        Controls.Add(header);
        ApplyTheme();
    }

    public void ApplyTheme()
    {
        BackColor = ThemeManager.CanvasBack;
        _lblBreadcrumb.ForeColor = ThemeManager.TextMuted;
        _lblTitle.ForeColor = ThemeManager.TextPrimary;
        _lblSub.ForeColor = ThemeManager.TextMuted;
        _lblStatus.ForeColor = _services.Ai.YapilandirildiMi ? ThemeManager.Success : ThemeManager.Warning;
        UiHelpers.RefreshButtonTheme(_cardInput);
        UiHelpers.ApplyGridTheme(_viewHistory);
        _cardInput.Invalidate();
        _cardOut.Invalidate();
        _cardHist.Invalidate();
    }

    public void RefreshData()
    {
        _gridHistory.DataSource = _services.AiSorgu.TumunuGetir()
            .Select(q => new
            {
                q.Id,
                q.Tarih,
                Tur = q.OzellikTipi.ToString(),
                Kullanici = q.Kullanici?.AdSoyad ?? "-",
                q.Soru,
                q.Yanit
            }).ToList();
        _viewHistory.BestFitColumns();
    }

    private async Task CalistirAsync(AiOzellikTipi tip)
    {
        _lblStatus.Text = "Durum: Gemini yanıtı bekleniyor...";
        Enabled = false;
        try
        {
            string soru = _memoPrompt.Text.Trim();
            string yanit = tip switch
            {
                AiOzellikTipi.Oneri => await _services.Ai.AracOnerAsync(soru, _services.Arac.MusaitAraclariGetir()),
                AiOzellikTipi.FiloAnalizi => await _services.Ai.FiloOzetiUretAsync(_services.Dashboard.OzetGetir()),
                _ => await _services.Ai.HasarNotuOzetleAsync(soru)
            };

            if (tip == AiOzellikTipi.FiloAnalizi)
                soru = "Filo sağlık ve bakım analizi";

            _memoResponse.Text = yanit;
            if (_services.AktifKullanici is not null)
                _services.AiSorgu.Kaydet(_services.AktifKullanici.Id, tip, soru, yanit);

            RefreshData();
            _lblStatus.Text = "Durum: Tamamlandı";
        }
        catch (Exception ex)
        {
            UiHelpers.ShowError(ex.Message);
            _lblStatus.Text = "Durum: Hata oluştu";
        }
        finally
        {
            Enabled = true;
        }
    }
}
