using System.IO;
using System.Text.Json;
using DevExpress.LookAndFeel;

namespace AracKiralama.UI.Infrastructure;

public enum AppThemePalette
{
    Cobalt = 0,
    Emerald = 1,
    Violet = 2,
    Amber = 3
}

public sealed class UserSettingsData
{
    public AppThemePalette Palette { get; set; } = AppThemePalette.Cobalt;
    public bool IsDark { get; set; }
    public string Language { get; set; } = "tr";
}

public static class ThemeManager
{
    private static readonly string SettingsPath = Path.Combine(AppContext.BaseDirectory, "user_settings.json");

    public static AppThemePalette CurrentPalette { get; private set; } = AppThemePalette.Cobalt;
    public static bool IsDark { get; private set; }
    public static event Action? ThemeChanged;

    // Palette definitions (Primary, Hover, DarkHeader, NavActiveDark, NavActiveForeDark, NavActiveLight)
    public static Color Primary => CurrentPalette switch
    {
        AppThemePalette.Emerald => Color.FromArgb(5, 150, 105),
        AppThemePalette.Violet => Color.FromArgb(124, 58, 237),
        AppThemePalette.Amber => Color.FromArgb(217, 119, 6),
        _ => Color.FromArgb(37, 99, 235)
    };

    public static Color PrimaryHover => CurrentPalette switch
    {
        AppThemePalette.Emerald => Color.FromArgb(4, 120, 87),
        AppThemePalette.Violet => Color.FromArgb(109, 40, 217),
        AppThemePalette.Amber => Color.FromArgb(180, 83, 9),
        _ => Color.FromArgb(29, 78, 216)
    };

    public static Color Danger => Color.FromArgb(220, 38, 38);
    public static Color Success => Color.FromArgb(22, 163, 74);
    public static Color Warning => Color.FromArgb(217, 119, 6);
    public static Color Teal => Color.FromArgb(13, 148, 136);
    public static Color Purple => Color.FromArgb(109, 40, 217);

    // Dynamic surface palette
    public static Color CanvasBack => IsDark ? Color.FromArgb(15, 23, 42) : Color.FromArgb(244, 247, 251);
    public static Color SidebarBack => IsDark ? Color.FromArgb(17, 24, 39) : Color.White;
    public static Color CardBack => IsDark ? Color.FromArgb(30, 41, 59) : Color.White;
    public static Color CardBorder => IsDark ? Color.FromArgb(51, 65, 85) : Color.FromArgb(226, 232, 240);

    public static Color HeaderBack => IsDark
        ? Color.FromArgb(17, 24, 39)
        : Color.White;

    public static Color HeaderFore => IsDark
        ? Color.FromArgb(241, 245, 249)
        : Color.FromArgb(15, 23, 42);

    public static Color HeaderButtonBack => IsDark
        ? Color.FromArgb(30, 41, 59)
        : Color.FromArgb(241, 245, 249);

    public static Color StatusBack => IsDark ? Color.FromArgb(15, 23, 42) : Color.FromArgb(248, 250, 252);
    public static Color TextPrimary => IsDark ? Color.FromArgb(241, 245, 249) : Color.FromArgb(15, 23, 42);
    public static Color TextMuted => IsDark ? Color.FromArgb(148, 163, 184) : Color.FromArgb(100, 116, 139);

    public static Color NavActiveBack => IsDark
        ? Blend(SidebarBack, Primary, 0.15)
        : Blend(SidebarBack, Primary, 0.09);

    public static Color NavActiveFore => IsDark
        ? Blend(Color.White, Primary, 0.45)
        : Primary;

    private static Color Blend(Color background, Color accent, double alpha) =>
        Color.FromArgb(
            (int)Math.Round(background.R * (1 - alpha) + accent.R * alpha),
            (int)Math.Round(background.G * (1 - alpha) + accent.G * alpha),
            (int)Math.Round(background.B * (1 - alpha) + accent.B * alpha));

    public static Color NavHoverBack => IsDark ? Color.FromArgb(30, 41, 59) : Color.FromArgb(241, 245, 249);
    public static Color GridEvenRow => IsDark ? Color.FromArgb(26, 36, 52) : Color.FromArgb(250, 252, 255);
    public static Color GridDivider => IsDark ? Color.FromArgb(51, 65, 85) : Color.FromArgb(235, 240, 246);
    public static Color OutlineBtnBack => IsDark ? Color.FromArgb(30, 41, 59) : Color.White;

    public static void LoadSavedSettings()
    {
        try
        {
            if (File.Exists(SettingsPath))
            {
                var data = JsonSerializer.Deserialize<UserSettingsData>(File.ReadAllText(SettingsPath));
                if (data is not null)
                {
                    CurrentPalette = data.Palette;
                    IsDark = data.IsDark;
                    Localization.SetLanguage(data.Language, save: false);
                }
            }
        }
        catch { /* ignore malformed settings */ }

        ApplyCurrent(save: false);
    }

    public static void SaveSettings()
    {
        try
        {
            var data = new UserSettingsData
            {
                Palette = CurrentPalette,
                IsDark = IsDark,
                Language = Localization.CurrentLanguage
            };
            File.WriteAllText(SettingsPath, JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true }));
        }
        catch { /* ignore write errors */ }
    }

    public static void SetPalette(AppThemePalette palette)
    {
        CurrentPalette = palette;
        ApplyCurrent(save: true);
    }

    public static void ApplyLight()
    {
        IsDark = false;
        ApplyCurrent(save: true);
    }

    public static void ApplyDark()
    {
        IsDark = true;
        ApplyCurrent(save: true);
    }

    public static void Toggle()
    {
        IsDark = !IsDark;
        ApplyCurrent(save: true);
    }

    private static void ApplyCurrent(bool save)
    {
        UserLookAndFeel.Default.SetSkinStyle("WXI", IsDark ? "Darkness" : "Clearness");
        if (save) SaveSettings();
        ThemeChanged?.Invoke();
    }
}
