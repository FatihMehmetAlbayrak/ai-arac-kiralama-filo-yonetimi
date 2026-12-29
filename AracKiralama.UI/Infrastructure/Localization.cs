namespace AracKiralama.UI.Infrastructure;

public static class Localization
{
    public static string CurrentLanguage { get; private set; } = "tr";
    public static event Action? LanguageChanged;

    private static readonly Dictionary<string, (string Tr, string En)> Strings = new()
    {
        ["app_title"] = ("AI Destekli Araç Kiralama ve Filo Yönetim Sistemi", "AI-Powered Car Rental & Fleet Management System"),
        ["brand_sub"] = ("Araç Kiralama & Filo Yönetimi", "Car Rental & Fleet Management"),
        ["theme_dark"] = ("🌙 Koyu", "🌙 Dark"),
        ["theme_light"] = ("☀ Açık", "☀ Light"),

        // Sidebar sections
        ["sec_general"] = ("GENEL", "GENERAL"),
        ["sec_mgmt"] = ("YÖNETİM MENÜSÜ", "MANAGEMENT"),
        ["sec_ai"] = ("YAPAY ZEKA", "ARTIFICIAL INTELLIGENCE"),
        ["sec_system"] = ("SİSTEM", "SYSTEM"),

        // Nav items
        ["nav_dashboard"] = ("Dashboard", "Dashboard"),
        ["nav_refresh"] = ("Yenile", "Refresh"),
        ["nav_fleet"] = ("Araç Filosu", "Vehicle Fleet"),
        ["nav_customers"] = ("Müşteriler", "Customers"),
        ["nav_rentals"] = ("Kiralamalar & Rezervasyon", "Rentals & Reservations"),
        ["nav_payments"] = ("Ödemeler & Depozito", "Payments & Deposits"),
        ["nav_maintenance"] = ("Bakım & Belge Uyarıları", "Maintenance & Docs"),
        ["nav_branches"] = ("Şubeler", "Branches"),
        ["nav_users"] = ("Kullanıcı Yönetimi", "User Management"),
        ["nav_ai"] = ("Gemini AI Asistanı", "Gemini AI Assistant"),
        ["nav_settings"] = ("Ayarlar", "Settings"),

        // Status bar
        ["status_user"] = ("Kullanıcı", "User"),
        ["status_ai_ready"] = ("Gemini AI: Hazır", "Gemini AI: Ready"),
        ["status_ai_missing"] = ("Gemini AI: API Anahtarı Bekleniyor", "Gemini AI: API Key Missing"),

        // Dashboard
        ["dash_breadcrumb"] = ("Genel  ›  Dashboard", "General  ›  Dashboard"),
        ["dash_title"] = ("Filo Dashboard", "Fleet Dashboard"),
        ["dash_sub"] = ("Araç filosu durumu, gelir-gider dengesi ve yaklaşan bakım/belge uyarılarını tek ekranda izleyin.", "Monitor fleet status, revenue-cost balance, and upcoming maintenance/document alerts."),
        ["kpi_total"] = ("TOPLAM ARAÇ", "TOTAL VEHICLES"),
        ["kpi_active"] = ("KİRADA / BAKIMDA", "RENTED / MAINT."),
        ["kpi_revenue"] = ("TOPLAM KİRA GELİRİ", "TOTAL REVENUE"),
        ["kpi_maint"] = ("TOPLAM BAKIM MALİYETİ", "MAINTENANCE COST"),
        ["chart_status"] = ("Filo Durum Dağılımı", "Fleet Status Distribution"),
        ["chart_branch"] = ("Şube Bazlı Araç Dağılımı", "Vehicles by Branch"),
        ["alerts_title"] = ("Yaklaşan Bakım ve Belge Uyarıları", "Upcoming Maintenance & Document Alerts"),

        // Settings
        ["set_breadcrumb"] = ("Sistem  ›  Ayarlar", "System  ›  Settings"),
        ["set_title"] = ("Ayarlar", "Settings"),
        ["set_sub"] = ("Uygulama dilini, renk temasını ve açık/koyu görünüm modunu özelleştirin.", "Customize application language, color theme, and light/dark appearance mode."),
        ["set_lang_title"] = ("Dil Seçeneği / Language", "Language / Dil Seçeneği"),
        ["set_lang_desc"] = ("Değişiklik anında uygulanır ve bir sonraki açılış için kaydedilir.", "Changes apply immediately and are saved for next launch."),
        ["set_mode_title"] = ("Görünüm Modu", "Appearance Mode"),
        ["set_mode_light"] = ("☀ Açık Tema", "☀ Light Mode"),
        ["set_mode_dark"] = ("🌙 Koyu Tema", "🌙 Dark Mode"),
        ["set_palette_title"] = ("Renk Teması (Her Tema Açık & Koyu Desteklidir)", "Color Theme (Each Supports Light & Dark)"),
        ["palette_cobalt"] = ("Kobalt Mavi", "Cobalt Blue"),
        ["palette_emerald"] = ("Zümrüt Yeşil", "Emerald Green"),
        ["palette_violet"] = ("Asil Mor", "Royal Violet"),
        ["palette_amber"] = ("Kehribar Turuncu", "Amber Orange"),
        ["set_status_title"] = ("Sistem Bilgisi", "System Information"),
        ["set_saved"] = ("Ayarlar otomatik kaydedildi.", "Settings saved automatically.")
    };

    public static string T(string key)
    {
        if (!Strings.TryGetValue(key, out var pair)) return key;
        return CurrentLanguage == "en" ? pair.En : pair.Tr;
    }

    public static void SetLanguage(string langCode, bool save = true)
    {
        var normalized = string.Equals(langCode, "en", StringComparison.OrdinalIgnoreCase) ? "en" : "tr";
        if (CurrentLanguage == normalized && !save) return;
        CurrentLanguage = normalized;
        if (save) ThemeManager.SaveSettings();
        LanguageChanged?.Invoke();
    }
}
