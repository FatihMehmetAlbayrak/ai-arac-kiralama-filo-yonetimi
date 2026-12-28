using System.Drawing.Printing;
using AracKiralama.Entities.Models;
using DevExpress.XtraPrinting;
using DevExpress.XtraReports.UI;

namespace AracKiralama.UI.Reports;

/// <summary>
/// Kiralama sözleşmesi PDF/yazdırma raporu (DevExpress XtraReport).
/// </summary>
public sealed class KiraSozlesmesiReport : XtraReport
{
    public KiraSozlesmesiReport(Kiralama kiralama)
    {
        PaperKind = DevExpress.Drawing.Printing.DXPaperKind.A4;
        Margins = new DevExpress.Drawing.DXMargins(50, 50, 50, 50);

        var header = new ReportHeaderBand { HeightF = 80 };
        var lblTitle = new XRLabel
        {
            Text = "ARAÇ KİRALAMA SÖZLEŞMESİ",
            BoundsF = new RectangleF(0, 10, 720, 35),
            Font = new Font("Segoe UI", 16F, FontStyle.Bold),
            TextAlignment = TextAlignment.MiddleCenter
        };
        var lblNo = new XRLabel
        {
            Text = $"Sözleşme No: #{kiralama.Id}    |    Tarih: {DateTime.Now:dd.MM.yyyy HH:mm}",
            BoundsF = new RectangleF(0, 48, 720, 22),
            Font = new Font("Segoe UI", 9.5F, FontStyle.Regular),
            TextAlignment = TextAlignment.MiddleCenter
        };
        header.Controls.AddRange([lblTitle, lblNo]);

        var detail = new DetailBand { HeightF = 440 };
        var lines = new[]
        {
            ("Araç Bilgisi", kiralama.Arac is null ? "-" : $"{kiralama.Arac.Plaka} — {kiralama.Arac.Marka} {kiralama.Arac.Model} ({kiralama.Arac.Yil}) [{kiralama.Arac.AracTipiAdi}]"),
            ("Müşteri", kiralama.Musteri is null ? "-" : $"{kiralama.Musteri.AdSoyad} (TC: {kiralama.Musteri.TcKimlikNo})"),
            ("Telefon / E-posta", kiralama.Musteri is null ? "-" : $"{kiralama.Musteri.Telefon} / {kiralama.Musteri.Email}"),
            ("Personel", kiralama.Kullanici?.AdSoyad ?? "-"),
            ("Başlangıç / Bitiş", $"{kiralama.BaslangicTarihi:dd.MM.yyyy}  —  {kiralama.PlanlananBitisTarihi:dd.MM.yyyy}"),
            ("Gerçek Teslim Tarihi", kiralama.GercekTeslimTarihi?.ToString("dd.MM.yyyy HH:mm") ?? "Henüz teslim alınmadı"),
            ("Çıkış / Dönüş KM", $"{kiralama.CikisKm:N0} km  /  {(kiralama.DonusKm.HasValue ? $"{kiralama.DonusKm:N0} km" : "-")}"),
            ("Günlük KM Limiti", $"{kiralama.GunlukKmLimiti:N0} km/gün"),
            ("Kira Tutarı", $"{kiralama.ToplamTutar:N2} ₺"),
            ("Gecikme Ücreti", $"{kiralama.GecikmeUcreti:N2} ₺"),
            ("KM Aşım Ücreti", $"{kiralama.KmAsimUcreti:N2} ₺"),
            ("Hasar Kesintisi", $"{kiralama.HasarKesintisi:N2} ₺"),
            ("Genel Toplam", $"{kiralama.GenelToplam:N2} ₺"),
            ("Depozito", $"{kiralama.Depozito:N2} ₺ ({(kiralama.DepozitoIadeEdildi ? "İade Edildi" : "Bekliyor")})"),
            ("Hasar / Teslim Notu", string.IsNullOrWhiteSpace(kiralama.HasarNotu) ? "Hasar notu bulunmamaktadır." : kiralama.HasarNotu)
        };

        float y = 10;
        foreach (var (key, val) in lines)
        {
            var lblKey = new XRLabel
            {
                Text = key + ":",
                BoundsF = new RectangleF(10, y, 200, 24),
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold)
            };
            var lblVal = new XRLabel
            {
                Text = val,
                BoundsF = new RectangleF(215, y, 500, 24),
                Font = new Font("Segoe UI", 9.5F, FontStyle.Regular)
            };
            detail.Controls.AddRange([lblKey, lblVal]);
            y += 26;
        }

        var footer = new ReportFooterBand { HeightF = 90 };
        footer.Controls.Add(new XRLabel
        {
            Text = "Teslim Eden (Şirket Yetkilisi)\n\nİmza: ______________________",
            BoundsF = new RectangleF(20, 15, 300, 65),
            Multiline = true,
            Font = new Font("Segoe UI", 9.5F)
        });
        footer.Controls.Add(new XRLabel
        {
            Text = "Teslim Alan (Müşteri)\n\nİmza: ______________________",
            BoundsF = new RectangleF(400, 15, 300, 65),
            Multiline = true,
            Font = new Font("Segoe UI", 9.5F)
        });

        Bands.AddRange([header, detail, footer]);
    }
}
