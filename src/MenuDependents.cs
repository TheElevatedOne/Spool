using System;
using System.Collections.Generic;
using Silksong.ModMenu.Elements;
using UnityEngine;
using UnityEngine.UI;

namespace Spool
{
    /// <summary>Sub-options: indented, and locked while the option they belong to is off.</summary>
    internal static class Dependents
    {
        private const float Indent = 40f;
        private static readonly List<(SelectableElement element, Func<bool> enabled)> list = new();
        private static bool watching;

        internal static void Clear() => list.Clear();

        internal static void Add(MenuElement element, Func<bool> enabled)
        {
            // Label and description move right; the value column stays where it is.
            foreach (Text text in element.Container.GetComponentsInChildren<Text>(true))
            {
                if (text.name != "Menu Option Label" && text.name != "Description")
                    continue;
                var rt = text.rectTransform;
                rt.anchoredPosition += new Vector2(Indent, 0f);
            }
            if (element is SelectableElement selectable)
                list.Add((selectable, enabled));
            Refresh();
        }

        /// <summary>Called once the menu is built; every setting change re-evaluates every sub-option.</summary>
        internal static void Watch()
        {
            Refresh();
            if (watching)
                return;
            watching = true;
            Settings.SkipIntro.ConfigFile.SettingChanged += (_, _) => Refresh();
        }

        internal static void Refresh()
        {
            list.RemoveAll(x => x.element == null || !x.element.Container);
            foreach (var (element, enabled) in list)
            {
                bool on;
                try { on = enabled(); }
                catch { on = true; }
                element.Interactable = on;
            }
        }
    }
}
