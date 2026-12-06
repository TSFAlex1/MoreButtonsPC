using System;
using System.Reflection;
using BeatSaberMarkupLanguage.Settings;
using HarmonyLib;
using IPA;
using IPA.Config.Stores;
using UnityEngine;
using IPAConfig = IPA.Config.Config;
using IPALogger = IPA.Logging.Logger;

namespace MoreButtonsPC
{
    [Plugin(RuntimeOptions.SingleStartInit)]
    public class Plugin
    {
        internal static IPALogger Log;
        Harmony harmony;
        bool menuRegistered;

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

            // BSML's settings singleton only exists once the menu has loaded, so poll until it does.
            var go = new GameObject("MoreButtonsPC.MenuRegistrar");
            UnityEngine.Object.DontDestroyOnLoad(go);
            go.AddComponent<Registrar>().Init(this);
        }

        class Registrar : MonoBehaviour
        {
            Plugin plugin; float next;
            public void Init(Plugin p) { plugin = p; }
            void Update()
            {
                if (Time.unscaledTime < next) return;
                next = Time.unscaledTime + 1f;
                if (plugin.TryRegisterMenu()) Destroy(gameObject);
            }
        }

        bool TryRegisterMenu()
        {
            if (menuRegistered) return true;
            try
            {
                BSMLSettings.Instance.AddSettingsMenu("MoreButtonsPC", "MoreButtonsPC.Views.settings.bsml", SettingsUI.Instance);
                menuRegistered = true;
                Log.Info("Settings menu registered");
            }
            catch (Exception) { /* not ready yet */ }
            return menuRegistered;
        }

        [OnExit]
        public void OnExit() { harmony?.UnpatchSelf(); }
    }
}
