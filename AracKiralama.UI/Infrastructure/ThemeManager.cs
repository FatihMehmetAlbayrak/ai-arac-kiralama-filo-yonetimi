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
        ? CurrentPalette switch
        {
            AppThemePalette.Emerald => Color.FromArgb(6, 56, 44),
            AppThemePalette.Violet => Color.FromArgb(49, 22, 89),
            AppThemePalette.Amber => Color.FromArgb(78, 41, 8),
            _ => Color.FromArgb(20, 36, 72)
        }
        : Primary;

    public static Color StatusBack => IsDark ? Color.FromArgb(15, 23, 42) : Color.FromArgb(248, 250, 252);
    public static Color TextPrimary => IsDark ? Color.FromArgb(241, 245, 249) : Color.FromArgb(15, 23, 42);
    public static Color TextMuted => IsDark ? Color.FromArgb(148, 163, 184) : Color.FromArgb(100, 116, 139);

    public static Color NavActiveBack => IsDark
        ? CurrentPalette switch
        {
            AppThemePalette.Emerald => Color.FromArgb(6, 78, 59),
            AppThemePalette.Violet => Color.FromArgb(76, 29, 149),
            AppThemePalette.Amber => Color.FromArgb(120, 53, 15),
            _ => Color.FromArgb(30, 58, 138)
        }
        : CurrentPalette switch
        {
            AppThemePalette.Emerald => Color.FromArgb(236, 253, 245),
            AppThemePalette.Violet => Color.FromArgb(245, 243, 255),
            AppThemePalette.Amber => Color.FromArgb(255, 251, 235),
            _ => Color.FromArgb(239, 246, 255)
        };

    public static Color NavActiveFore => IsDark
        ? CurrentPalette switch
        {
            AppThemePalette.Emerald => Color.FromArgb(110, 231, 183),
            AppThemePalette.Violet => Color.FromArgb(196, 181, 253),
            AppThemePalette.Amber => Color.FromArgb(253, 230, 138),
            _ => Color.FromArgb(147, 197, 253)
        }
        : Primary;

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
