using System;
using System.Collections.Generic;
using System.Linq;
using GlobalSettings;
using Silksong.ModMenu.Elements;
using UnityEngine;
using UnityEngine.UI;

namespace Spool
{
    /// <summary>
    /// Game icons beside menu buttons (the Tools screen shows each tool's inventory sprite left of its name). The sprite
    /// is looked up when the button is first shown, so the menu can be built before the tool list has loaded.
    /// </summary>
    internal static class MenuIcons
    {
        internal static TextButton WithToolIcon(TextButton button, Func<ToolItem> tool)
        {
            Attach(button.ButtonText, () => tool()?.InventorySpriteBase);
            return button;
        }

        internal static void Attach(Text text, Func<Sprite> sprite)
        {
            var go = new GameObject("Spool Icon", typeof(RectTransform), typeof(Image), typeof(MenuIcon));
            go.layer = text.gameObject.layer;
            go.transform.SetParent(text.transform, false);
            var icon = go.GetComponent<MenuIcon>();
            icon.Text = text;
            icon.Resolve = sprite;
        }

        private static Dictionary<string, Sprite> sprites;

        /// <summary>
        /// A loaded game sprite by name (inventory and UI atlases are in memory from the main menu on). The first name
        /// that exists wins; the cache is rebuilt when a name is missing, in case it loads later.
        /// </summary>
        internal static Sprite Named(params string[] names)
        {
            for (int pass = 0; pass < 2; pass++)
            {
                if (sprites == null || pass == 1)
                {
                    sprites = new Dictionary<string, Sprite>();
                    foreach (Sprite sprite in Resources.FindObjectsOfTypeAll<Sprite>())
                    {
                        if (!sprite)
                            continue;
                        string name = sprite.name.Replace("(Clone)", string.Empty).Trim();
                        if (!sprites.ContainsKey(name))
                            sprites[name] = sprite;
                    }
                }
                foreach (string name in names)
                    if (sprites.TryGetValue(name, out Sprite found) && found)
                        return found;
            }
            return null;
        }

        /// <summary>Internal tool name first, then the English display name (the menu labels use the game's names).</summary>
        internal static ToolItem Tool(string internalName, string displayName = null)
        {
            ToolItem tool = string.IsNullOrEmpty(internalName) ? null : ToolItemManager.GetToolByName(internalName);
            if (!tool && displayName != null)
                tool = ToolItemManager.GetAllTools()?.FirstOrDefault(t => t && (string)t.DisplayName == displayName);
            return tool;
        }

        internal static ToolItem Safe(Func<ToolItem> get)
        {
            try { return get(); }
            catch { return null; }
        }

        private class MenuIcon : MonoBehaviour
        {
            public Text Text;
            public Func<Sprite> Resolve;
            private Image image;

            private void OnEnable() => Refresh();

            private void LateUpdate() => Place();

            private void Refresh()
            {
                image ??= GetComponent<Image>();
                if (!image.sprite)
                {
                    try { image.sprite = Resolve?.Invoke(); }
                    catch (Exception e) { SpoolPlugin.Log.LogWarning($"Menu icon: {e.Message}"); }
                }
                image.preserveAspect = true;
                image.raycastTarget = false;
                image.enabled = image.sprite;
            }

            /// <summary>Square box as tall as two lines of the label, just left of the centred text.</summary>
            private void Place()
            {
                if (!Text || !image.enabled)
                    return;
                var rt = (RectTransform)transform;
                float size = Text.fontSize * 1.6f;
                rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
                rt.pivot = new Vector2(1f, 0.5f);
                rt.sizeDelta = new Vector2(size, size);
                rt.anchoredPosition = new Vector2(-Text.preferredWidth / 2f - Text.fontSize * 0.5f, 0f);
                image.color = new Color(1f, 1f, 1f, Text.color.a);
            }
        }
    }
}
