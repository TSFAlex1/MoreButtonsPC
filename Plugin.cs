using System;
using System.Reflection;
using BeatSaberMarkupLanguage.Settings;
using BeatSaberMarkupLanguage.Util;
using HarmonyLib;
using IPA;
using IPA.Config.Stores;
using IPAConfig = IPA.Config.Config;
using IPALogger = IPA.Logging.Logger;

namespace MoreButtonsPC
{
    [Plugin(RuntimeOptions.SingleStartInit)]
    public class Plugin
    {
        internal static IPALogger Log;
        Harmony harmony;

        [Init]
        public Plugin(IPALogger logger, IPAConfig config)
        {
            Log = logger;
            PluginConfig.Instance = config.Generated<PluginConfig>();
        }

        [OnStart]
        public void OnStart()
        {
            harmony = new Harmony("com.tsfalex1.morebuttonspc");
            try { harmony.PatchAll(Assembly.GetExecutingAssembly()); Log.Info("Keyboard patched"); }
            catch (Exception e) { Log.Error(e); }

            // BSML's settings only exist once the menu is loading (and are rebuilt after an in-game restart).
            MainMenuAwaiter.MainMenuInitializing += RegisterMenu;
        }

        static void RegisterMenu()
        {
            try
            {
                BSMLSettings.Instance.AddSettingsMenu("MoreButtonsPC", "MoreButtonsPC.Views.settings.bsml", SettingsUI.Instance);
                Log.Info("Settings menu registered");
            }
            catch (Exception e) { Log.Error(e); }
        }

        [OnExit]
        public void OnExit()
        {
            MainMenuAwaiter.MainMenuInitializing -= RegisterMenu;
            harmony?.UnpatchSelf();
        }
    }
}
