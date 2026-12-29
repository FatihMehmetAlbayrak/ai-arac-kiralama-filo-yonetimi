using AracKiralama.UI.Infrastructure;
using DevExpress.XtraEditors;

namespace AracKiralama.UI.Forms;

public sealed class LoginForm : XtraForm
{
    private readonly AppServices _services;
    private readonly TextEdit _txtKullanici;
    private readonly TextEdit _txtParola;
    private readonly Button _btnGiris;

    public LoginForm(AppServices services)
    {
        _services = services;

        Text = "Giriş — FiloAI";
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(450, 360);
        BackColor = ThemeManager.CanvasBack;

        var topAccent = new Panel { Dock = DockStyle.Top, Height = 82, BackColor = ThemeManager.Primary };
        var lblBrand = new Label
        {
            Text = "FiloAI",
            Font = new Font("Segoe UI", 19F, FontStyle.Bold),
            ForeColor = Color.White,
            Location = new Point(26, 14),
            AutoSize = true
        };
        var lblBrandSub = new Label
        {
            Text = "AI Destekli Araç Kiralama ve Filo Yönetim Sistemi",
            Font = new Font("Segoe UI", 9.25F),
            ForeColor = Color.FromArgb(219, 234, 254),
            Location = new Point(28, 50),
            AutoSize = true
        };
        topAccent.Controls.AddRange([lblBrand, lblBrandSub]);

        var card = new RoundedCardPanel { Location = new Point(24, 102), Size = new Size(402, 210), Padding = new Padding(18) };

        var lblUser = new Label { Text = "Kullanıcı Adı", Font = new Font("Segoe UI", 9F, FontStyle.Bold), ForeColor = ThemeManager.TextPrimary, Location = new Point(20, 18), AutoSize = true };
        _txtKullanici = new TextEdit { Location = new Point(20, 38), Width = 362, Text = "admin", Font = new Font("Segoe UI", 10F) };

        var lblPass = new Label { Text = "Parola", Font = new Font("Segoe UI", 9F, FontStyle.Bold), ForeColor = ThemeManager.TextPrimary, Location = new Point(20, 78), AutoSize = true };
        _txtParola = new TextEdit { Location = new Point(20, 98), Width = 362, Text = "admin123", Font = new Font("Segoe UI", 10F) };
        _txtParola.Properties.UseSystemPasswordChar = true;

        _btnGiris = UiHelpers.CreatePrimaryButton("Giriş Yap", 242);
        _btnGiris.Location = new Point(20, 148);
        _btnGiris.Height = 38;
        _btnGiris.Click += (_, _) => GirisYap();

        var btnIptal = UiHelpers.CreateOutlineButton("Çıkış", 110);
        btnIptal.Location = new Point(272, 148);
        btnIptal.Height = 38;
        btnIptal.DialogResult = DialogResult.Cancel;

        card.Controls.AddRange([lblUser, _txtKullanici, lblPass, _txtParola, _btnGiris, btnIptal]);

        var lblHint = new Label
        {
            Text = "Demo hesaplar: admin / admin123   |   personel / personel123",
            Location = new Point(24, 326),
            AutoSize = true,
            Font = new Font("Segoe UI", 8.5F),
            ForeColor = ThemeManager.TextMuted
        };

        AcceptButton = _btnGiris;
        CancelButton = btnIptal;

        Controls.AddRange([topAccent, card, lblHint]);
    }

    private void GirisYap()
    {
        var user = _services.Auth.GirisYap(_txtKullanici.Text, _txtParola.Text);
        if (user is null)
        {
            UiHelpers.ShowError("Kullanıcı adı veya parola hatalı.", "Giriş Başarısız");
            _txtParola.SelectAll();
            _txtParola.Focus();
            return;
        }

        _services.AktifKullanici = user;
        DialogResult = DialogResult.OK;
        Close();
    }
}
