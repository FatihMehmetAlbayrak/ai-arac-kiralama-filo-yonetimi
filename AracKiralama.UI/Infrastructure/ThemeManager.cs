using DevExpress.LookAndFeel;

namespace AracKiralama.UI.Infrastructure;

public static class ThemeManager
{
    public static bool IsDark { get; private set; }
    public static event Action? ThemeChanged;

    // Brand colors (#2563EB cobalt blue)
    public static Color Primary => Color.FromArgb(37, 99, 235);
    public static Color PrimaryHover => Color.FromArgb(29, 78, 216);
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
    public static Color HeaderBack => IsDark ? Color.FromArgb(20, 36, 72) : Primary;
    public static Color StatusBack => IsDark ? Color.FromArgb(15, 23, 42) : Color.FromArgb(248, 250, 252);
    public static Color TextPrimary => IsDark ? Color.FromArgb(241, 245, 249) : Color.FromArgb(15, 23, 42);
    public static Color TextMuted => IsDark ? Color.FromArgb(148, 163, 184) : Color.FromArgb(100, 116, 139);
    public static Color NavActiveBack => IsDark ? Color.FromArgb(30, 58, 138) : Color.FromArgb(239, 246, 255);
    public static Color NavActiveFore => IsDark ? Color.FromArgb(147, 197, 253) : Primary;
    public static Color NavHoverBack => IsDark ? Color.FromArgb(30, 41, 59) : Color.FromArgb(241, 245, 249);
    public static Color GridEvenRow => IsDark ? Color.FromArgb(26, 36, 52) : Color.FromArgb(250, 252, 255);
    public static Color GridDivider => IsDark ? Color.FromArgb(51, 65, 85) : Color.FromArgb(235, 240, 246);
    public static Color OutlineBtnBack => IsDark ? Color.FromArgb(30, 41, 59) : Color.White;

    public static void ApplyLight()
    {
        IsDark = false;
        UserLookAndFeel.Default.SetSkinStyle("WXI", "Clearness");
        ThemeChanged?.Invoke();
    }

    public static void ApplyDark()
    {
        IsDark = true;
        UserLookAndFeel.Default.SetSkinStyle("WXI", "Darkness");
        ThemeChanged?.Invoke();
    }

    public static void Toggle()
    {
        if (IsDark) ApplyLight();
        else ApplyDark();
    }
}
