using System.Configuration;

namespace JsonFormatterApp.Properties
{
    internal sealed partial class Settings : ApplicationSettingsBase
    {
        private static Settings defaultInstance = new Settings();

        public static Settings Default => defaultInstance;

        [UserScopedSetting]
        [DefaultSettingValue("False")]
        public bool IsDarkTheme
        {
            get => (bool)this["IsDarkTheme"];
            set => this["IsDarkTheme"] = value;
        }
    }
}