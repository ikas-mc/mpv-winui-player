namespace mpv_winui.Modules.Language
{
    public partial class AppLang
    {
        public string Shortcuts { get; set; } = "Shortcuts";
        public string ShortcutsSelectedKey { get; set; } = "Selected key";
        public string ShortcutsFilterMapped { get; set; } = "Parsed";
        public string ShortcutsFilterUnmapped { get; set; } = "Other";
        public string ShortcutsSearchPlaceholder { get; set; } = "Search key, command, or comment";
        public string ShortcutsMouse { get; set; } = "Mouse";
        public string ShortcutsShowNumpad { get; set; } = "Numpad";
        public string ShortcutsShowNumpadHint { get; set; } = "Show the numeric keypad in the keyboard view.";
        public string ShortcutsWeak { get; set; } = "built-in";
        public string ShortcutsInactive { get; set; } = "inactive";
        public string ShortcutsBuiltIn { get; set; } = "Built-in shortcuts";
        public string ShortcutsBuiltInHint { get; set; } = "Same as the input-default-bindings option. Toggling only changes this view.";
        public string ShortcutsExecuteOnClick { get; set; } = "Execute on click";
        public string ShortcutsExecuteOnClickHint { get; set; } = "Run the shortcut command when a key is clicked.";
    }
}
