using BeatSaberMarkupLanguage.Attributes;
using UnityEngine;

namespace MoreButtonsPC
{
    internal class SettingsUI
    {
        public static readonly SettingsUI Instance = new SettingsUI();

        public const string GithubProfile = "https://github.com/TSFAlex1";
        public const string GithubSource = "https://github.com/TSFAlex1/MoreButtonsPC";

        [UIValue("version")] public string Version => "Version " + typeof(Plugin).Assembly.GetName().Version.ToString(3);

        [UIValue("enabled")]
        public bool Enabled { get => PluginConfig.Instance.Enabled; set => PluginConfig.Instance.Enabled = value; }

        [UIValue("one-time-shift")]
        public bool OneTimeShift { get => PluginConfig.Instance.OneTimeShift; set => PluginConfig.Instance.OneTimeShift = value; }

        [UIValue("tint-caps")]
        public bool TintCaps { get => PluginConfig.Instance.TintCaps; set => PluginConfig.Instance.TintCaps = value; }

        [UIAction("open-profile")] void OpenProfile() => Application.OpenURL(GithubProfile);
        [UIAction("open-source")] void OpenSource() => Application.OpenURL(GithubSource);
    }
}
