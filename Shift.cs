// Caps / shift handling. This is the part of the keyboard that differs between game versions.
using System.Reflection;
using HarmonyLib;
using HMUI;
using UnityEngine;

namespace MoreButtonsPC
{
#if BS_1_44
    // 1.44 has its own Lowercase / UppercaseOnce / Uppercase states (and icons), with caps lock on a double tap.
    internal static class Shift
    {
        static readonly MethodInfo SetState = AccessTools.Method(typeof(HMUI.UIKeyboard), "SetCapsLockState");
        static readonly MethodInfo SetCap = AccessTools.Method(typeof(HMUI.UIKeyboard), "SetKeyboardCapitalization");
        static readonly FieldInfo StartState = AccessTools.Field(typeof(HMUI.UIKeyboard), "_startsCapsLockState");

        public static void Set(HMUI.UIKeyboard kb, CapsLockState state)
        {
            SetState.Invoke(kb, new object[] { state });
            SetCap.Invoke(kb, new object[] { kb.shouldCapitalize });
        }

        public static void Reset(HMUI.UIKeyboard kb, KbState st) => Set(kb, (CapsLockState)StartState.GetValue(kb));
    }

    // With the option on, every tap steps off -> shift -> caps lock -> off, however slowly you tap.
    [HarmonyPatch(typeof(HMUI.UIKeyboard), "HandleCapsLockPressed")]
    internal static class CapsPatch
    {
        static bool Prefix(HMUI.UIKeyboard __instance)
        {
            if (!Kb.States.TryGetValue(__instance, out _) || !PluginConfig.Instance.OneTimeShift) return true;
            Shift.Set(__instance, (CapsLockState)(((int)__instance.capsLockState + 1) % 3));
            return false;
        }
    }

    // Runs after the game has swapped its own icon, so the tint goes on top.
    [HarmonyPatch(typeof(HMUI.UIKeyboard), "SetCapsLockState")]
    internal static class TintPatch
    {
        static void Postfix(HMUI.UIKeyboard __instance)
        {
            if (!Kb.States.TryGetValue(__instance, out var st)) return;
            Kb.Tint(st, (int)__instance.capsLockState);
        }
    }
#else
    // 1.40.8 only has an on/off caps flag, so the mod keeps track of the third state itself.
    internal static class Shift
    {
        static readonly FieldInfo ShouldCap = AccessTools.Field(typeof(HMUI.UIKeyboard), "_shouldCapitalize");
        static readonly MethodInfo SetCap = AccessTools.Method(typeof(HMUI.UIKeyboard), "SetKeyboardCapitalization");

        public static void Apply(HMUI.UIKeyboard kb, KbState st)
        {
            bool on = st.Shift != 0;
            ShouldCap.SetValue(kb, on);
            SetCap.Invoke(kb, new object[] { on });
            Kb.Tint(st, st.Shift);
        }

        public static void Reset(HMUI.UIKeyboard kb, KbState st)
        {
            st.Shift = 0;
            Apply(kb, st);
        }
    }

    [HarmonyPatch(typeof(HMUI.UIKeyboard), "HandleCapsLockPressed")]
    internal static class CapsPatch
    {
        static bool Prefix(HMUI.UIKeyboard __instance)
        {
            if (!Kb.States.TryGetValue(__instance, out var st)) return true;
            if (PluginConfig.Instance.OneTimeShift) st.Shift = (st.Shift + 1) % 3;   // off -> shift -> caps lock -> off
            else st.Shift = st.Shift == 0 ? 2 : 0;                                   // plain caps lock toggle
            Shift.Apply(__instance, st);
            return false;
        }
    }

    // A one-time shift is used up by the next letter.
    [HarmonyPatch(typeof(HMUI.UIKeyboard), "HandleKeyPress")]
    internal static class ShiftConsumePatch
    {
        static void Postfix(HMUI.UIKeyboard __instance, KeyCode keyCode)
        {
            if (!Kb.States.TryGetValue(__instance, out var st)) return;
            if (st.Shift == 1 && keyCode > KeyCode.BackQuote && keyCode < KeyCode.LeftCurlyBracket)
            {
                st.Shift = 0;
                Shift.Apply(__instance, st);
            }
        }
    }
#endif
}
