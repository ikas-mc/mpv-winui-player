using static mpv.Keycodes;

namespace mpv_winui.Modules.Shortcuts
{
    internal static class MpvKeyNameConverter
    {
        public static string Convert(int code)
        {
            return mp_input_get_key_name(mp_normalize_keycode(code)) ?? string.Empty;
        }
    }
}
