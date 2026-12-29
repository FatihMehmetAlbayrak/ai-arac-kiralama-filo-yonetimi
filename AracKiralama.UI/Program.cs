using AracKiralama.UI.Forms;
using AracKiralama.UI.Infrastructure;
using DevExpress.Skins;
using DevExpress.XtraEditors;

namespace AracKiralama.UI;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        WindowsFormsSettings.EnableFormSkins();
        SkinManager.EnableFormSkins();
        ThemeManager.LoadSavedSettings();

        try
        {
            using var services = new AppServices();
            using var loginForm = new LoginForm(services);

            if (loginForm.ShowDialog() == DialogResult.OK && services.AktifKullanici is not null)
            {
                Application.Run(new MainForm(services));
            }
        }
        catch (Exception ex)
        {
            XtraMessageBox.Show(
                $"Uygulama başlatılırken hata oluştu:\n{ex.Message}",
                "Başlatma Hatası",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }
}
