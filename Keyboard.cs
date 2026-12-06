using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using HarmonyLib;
using HMUI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MoreButtonsPC
{
    internal class KbState
    {
        public int Page;       // index into Kb.Pages
        public int Shift;      // 0 none, 1 one-time, 2 caps lock
        public UIKeyboardKey[] Digits = new UIKeyboardKey[10];
        public UIKeyboardKey Next, Prev;
        public Graphic CapsGraphic;
        public Color CapsOrig;
    }

    internal static class Kb
    {
        public const KeyCode NextKey = (KeyCode)(-10);
        public const KeyCode PrevKey = (KeyCode)(-11);

        // Index i is the number-pad key for digit i (0 = bottom middle, 9 = top right).
        // Pad layout:   7 8 9 / 4 5 6 / 1 2 3 / [prev] 0 [next]
        public static readonly string[] Pages =
        {
            "0123456789",
            ".,?!'\":;@&",
            "+-*/=%^<>|",
            "()[]{}$#~_",
            "`\\\u00b0\u00a3\u00a5\u00a9\u00ae\u00a7\u00b1\u00d7",
        };
        public static readonly string[] Labels = { "123", "?!", "+=", "$#", "°£" };

        public static readonly ConditionalWeakTable<HMUI.UIKeyboard, KbState> States = new ConditionalWeakTable<HMUI.UIKeyboard, KbState>();

        static readonly FieldInfo KeyCodeField = AccessTools.Field(typeof(UIKeyboardKey), "_keyCode");
        static readonly FieldInfo ShouldCap = AccessTools.Field(typeof(HMUI.UIKeyboard), "_shouldCapitalize");
        static readonly FieldInfo KeyEvent = AccessTools.Field(typeof(HMUI.UIKeyboard), "keyWasPressedEvent");
        static readonly MethodInfo SetCap = AccessTools.Method(typeof(HMUI.UIKeyboard), "SetKeyboardCapitalization");

        public static int NextPage(int p) => (p + 1) % Pages.Length;
        public static int PrevPage(int p) => (p + Pages.Length - 1) % Pages.Length;

        public static void SetKeyCode(UIKeyboardKey k, KeyCode c) => KeyCodeField.SetValue(k, c);

        static void SetText(UIKeyboardKey k, string s)
        {
            if (k == null) return;
            var t = k.GetComponentInChildren<TextMeshProUGUI>(true);
            if (t != null) t.text = s;
        }

        public static void ApplyPage(KbState st)
        {
            string p = Pages[st.Page];
            for (int i = 0; i < 10; i++) SetText(st.Digits[i], i < p.Length ? p[i].ToString() : "");
            SetText(st.Next, Labels[NextPage(st.Page)]);
            SetText(st.Prev, Labels[PrevPage(st.Page)]);
        }

        public static void ApplyShift(HMUI.UIKeyboard kb, KbState st)
        {
            bool on = st.Shift != 0;
            ShouldCap.SetValue(kb, on);
            SetCap.Invoke(kb, new object[] { on });
            if (st.CapsGraphic != null)
            {
                Color c = st.CapsOrig;
                if (PluginConfig.Instance.TintCaps)
                    c = st.Shift == 1 ? new Color(0.3f, 0.8f, 1f, st.CapsOrig.a)
                      : st.Shift == 2 ? new Color(1f, 0.75f, 0.2f, st.CapsOrig.a) : st.CapsOrig;
                st.CapsGraphic.color = c;
            }
        }

        // The layout group does not always spread the cloned keys out, so make sure they never overlap.
        public static void FixRow(KbState st)
        {
            var zero = st.Digits[0];
            if (zero == null || st.Prev == null || st.Next == null) return;
            var row = zero.transform.parent as RectTransform;
            if (row == null) return;
            LayoutRebuilder.ForceRebuildLayoutImmediate(row);
            var rz = (RectTransform)zero.transform;
            var rp = (RectTransform)st.Prev.transform;
            var rn = (RectTransform)st.Next.transform;
            if (Mathf.Abs(rp.anchoredPosition.x - rz.anchoredPosition.x) < 0.1f || Mathf.Abs(rn.anchoredPosition.x - rz.anchoredPosition.x) < 0.1f)
            {
                float w = rz.rect.width > 0.1f ? rz.rect.width : 7f;
                float cx = row.rect.width > 0.1f ? row.rect.width / 2f : 10.5f;
                float y = rz.anchoredPosition.y;
                rp.anchoredPosition = new Vector2(cx - w, y);
                rz.anchoredPosition = new Vector2(cx, y);
                rn.anchoredPosition = new Vector2(cx + w, y);
            }
        }

        public static void Reset(HMUI.UIKeyboard kb)
        {
            if (!States.TryGetValue(kb, out var st)) return;
            st.Page = 0; st.Shift = 0;
            FixRow(st);
            ApplyPage(st);
            ApplyShift(kb, st);
        }

        public static void Press(HMUI.UIKeyboard kb, char c) => (KeyEvent.GetValue(kb) as Action<char>)?.Invoke(c);
    }

    [HarmonyPatch(typeof(HMUI.UIKeyboard), "Awake")]
    internal static class AwakePatch
    {
        static void Prefix(HMUI.UIKeyboard __instance)
        {
            if (!PluginConfig.Instance.Enabled) return;
            try
            {
                var st = new KbState();
                UIKeyboardKey caps = null;
                foreach (var k in __instance.GetComponentsInChildren<UIKeyboardKey>(true))
                {
                    int c = (int)k.keyCode;
                    if (c >= 256 && c <= 265) st.Digits[c - 256] = k;
                    else if (k.keyCode == KeyCode.CapsLock) caps = k;
                }
                var zero = st.Digits[0];
                if (zero == null) { Plugin.Log.Warn("No number pad found; leaving the keyboard alone"); return; }

                // The bottom row of the pad only holds "0"; add a key on each side of it.
                // Clones keep the original 7x7 size, so the three keys fill the row exactly.
                var parent = zero.transform.parent;
                var prev = UnityEngine.Object.Instantiate(zero.gameObject, parent, false).GetComponent<UIKeyboardKey>();
                var next = UnityEngine.Object.Instantiate(zero.gameObject, parent, false).GetComponent<UIKeyboardKey>();
                prev.gameObject.name = "PrevPage"; next.gameObject.name = "NextPage";
                Kb.SetKeyCode(prev, Kb.PrevKey); Kb.SetKeyCode(next, Kb.NextKey);
                int idx = zero.transform.GetSiblingIndex();
                prev.transform.SetSiblingIndex(idx);          // [prev] 0 [next]
                next.transform.SetSiblingIndex(idx + 2);
                st.Prev = prev; st.Next = next;

                if (caps != null)
                {
                    var arrow = caps.transform.Find("Arrow");
                    st.CapsGraphic = (arrow != null ? arrow.GetComponent<Graphic>() : null) ?? caps.GetComponentInChildren<Graphic>(true);
                    if (st.CapsGraphic != null) st.CapsOrig = st.CapsGraphic.color;
                }
                Kb.States.Add(__instance, st);
            }
            catch (Exception e) { Plugin.Log.Error(e); }
        }

        static void Postfix(HMUI.UIKeyboard __instance)
        {
            if (Kb.States.TryGetValue(__instance, out var st)) { Kb.FixRow(st); Kb.ApplyPage(st); }
        }
    }

    [HarmonyPatch(typeof(HMUI.UIKeyboard), "HandleKeyPress")]
    internal static class KeyPressPatch
    {
        static bool Prefix(HMUI.UIKeyboard __instance, KeyCode keyCode)
        {
            if (!Kb.States.TryGetValue(__instance, out var st)) return true;
            int c = (int)keyCode;
            if (keyCode == Kb.NextKey || keyCode == Kb.PrevKey)
            {
                st.Page = keyCode == Kb.NextKey ? Kb.NextPage(st.Page) : Kb.PrevPage(st.Page);
                Kb.ApplyPage(st);
                return false;
            }
            if (c >= 256 && c <= 265)
            {
                string p = Kb.Pages[st.Page];
                int i = c - 256;
                if (i < p.Length) Kb.Press(__instance, p[i]);
                return false;
            }
            return true;
        }

        static void Postfix(HMUI.UIKeyboard __instance, KeyCode keyCode)
        {
            if (!Kb.States.TryGetValue(__instance, out var st)) return;
            // a one-time shift is used up by the next letter
            if (st.Shift == 1 && keyCode > KeyCode.BackQuote && keyCode < KeyCode.LeftCurlyBracket)
            {
                st.Shift = 0;
                Kb.ApplyShift(__instance, st);
            }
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
            Kb.ApplyShift(__instance, st);
            return false;
        }
    }

    // Every time the keyboard opens, go back to the digit page with shift off.
    [HarmonyPatch]
    internal static class ManagerOpenPatch
    {
        static MethodBase TargetMethod() => AccessTools.Method(AccessTools.TypeByName("UIKeyboardManager"), "OpenKeyboardFor");
        static bool Prepare() => TargetMethod() != null;
        static void Postfix(object __instance)
        {
            var kb = Traverse.Create(__instance).Field("_uiKeyboard").GetValue<HMUI.UIKeyboard>();
            if (kb != null) Kb.Reset(kb);
        }
    }
}
