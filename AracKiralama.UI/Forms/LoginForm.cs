using AracKiralama.UI.Infrastructure;
using DevExpress.XtraEditors;

namespace AracKiralama.UI.Forms;

public sealed class LoginForm : XtraForm
{
    private readonly AppServices _services;
    private readonly TextEdit _txtKullanici;
    private readonly TextEdit _txtParola;
    private readonly SimpleButton _btnGiris;

    public LoginForm(AppServices services)
    {
        _services = services;

        Text = "Giriş — AI Araç Kiralama ve Filo Yönetim Sistemi";
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(440, 310);

        var lblTitle = new LabelControl
        {
            Text = "AI Destekli Araç Kiralama\nve Filo Yönetim Sistemi",
            Location = new Point(30, 22),
            AutoSizeMode = LabelAutoSizeMode.Vertical,
            Width = 380
        };
        lblTitle.Appearance.Font = new Font("Segoe UI", 14F, FontStyle.Bold);

        var lblSub = new LabelControl
        {
            Text = "Devam etmek için kullanıcı bilgilerinizle giriş yapın.",
            Location = new Point(30, 82),
            AutoSizeMode = LabelAutoSizeMode.Horizontal
        };

        var lblUser = new LabelControl { Text = "Kullanıcı Adı:", Location = new Point(30, 120) };
        _txtKullanici = new TextEdit { Location = new Point(30, 140), Width = 380, Text = "admin" };

        var lblPass = new LabelControl { Text = "Parola:", Location = new Point(30, 178) };
        _txtParola = new TextEdit { Location = new Point(30, 198), Width = 380, Text = "admin123" };
        _txtParola.Properties.UseSystemPasswordChar = true;

        _btnGiris = new SimpleButton
        {
            Text = "Giriş Yap",
            Location = new Point(30, 240),
            Width = 260,
            Height = 36
        };
        _btnGiris.Click += (_, _) => GirisYap();

        var btnIptal = new SimpleButton
        {
            Text = "Çıkış",
            Location = new Point(300, 240),
            Width = 110,
            Height = 36,
            DialogResult = DialogResult.Cancel
        };

        var lblHint = new LabelControl
        {
            Text = "Demo hesaplar: admin / admin123  |  personel / personel123",
            Location = new Point(30, 284),
            AutoSizeMode = LabelAutoSizeMode.Horizontal
        };
        lblHint.Appearance.ForeColor = Color.DimGray;

        AcceptButton = _btnGiris;
        CancelButton = btnIptal;

        Controls.AddRange([lblTitle, lblSub, lblUser, _txtKullanici, lblPass, _txtParola, _btnGiris, btnIptal, lblHint]);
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
