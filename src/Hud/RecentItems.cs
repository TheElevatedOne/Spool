// Port of "RecentItemsDisplay" by flibber (https://github.com/flibber-hk/Silksong.RecentItemsDisplay),
// rewritten on Harmony and plain Unity UI. The list lives for the session and is not saved with the game.
using System;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using HutongGames.PlayMaker;
using HutongGames.PlayMaker.Actions;
using TeamCherry.Localization;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace Spool.Hud
{
    [HarmonyPatch]
    internal static class RecentItems
    {
        private const int MaxItems = 15;
        private static readonly Vector2 Anchor = new Vector2(0.9f, 0.9f);
        private static readonly List<(Sprite sprite, string text)> entries = new List<(Sprite, string)>();
        private static GameObject canvas;
        private static GameObject title;
        private static readonly List<GameObject> rows = new List<GameObject>();
        private static Font font;
        private static bool paused;

        public static void Init() => SceneManager.activeSceneChanged += (_, to) =>
        {
            if (to.name == "Menu_Title")
            {
                entries.Clear();
                Destroy();
            }
        };

        public static void Refresh()
        {
            Destroy();
            if (HeroController.instance)
                Build();
        }

        private static void Add(Sprite sprite, string text)
        {
            if (string.IsNullOrEmpty(text))
                return;
            entries.Add((sprite, text));
            if (entries.Count > MaxItems)
                entries.RemoveAt(0);
            Refresh();
        }

        private static Font Font
        {
            get
            {
                if (!font)
                    font = Resources.FindObjectsOfTypeAll<Font>().FirstOrDefault(f => f.name == "Perpetua") ??
                           Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
                return font;
            }
        }

        private static void Destroy()
        {
            if (canvas)
                Object.Destroy(canvas);
            canvas = null;
            title = null;
            rows.Clear();
        }

        private static RectTransform Rect(GameObject go, Transform parent, Vector2 size, Vector2 anchor)
        {
            go.transform.SetParent(parent, false);
            var rect = go.GetComponent<RectTransform>() ?? go.AddComponent<RectTransform>();
            rect.sizeDelta = size;
            rect.anchorMin = anchor;
            rect.anchorMax = anchor;
            rect.anchoredPosition = Vector2.zero;
            return rect;
        }

        private static GameObject Label(Transform parent, string text, Vector2 size, Vector2 anchor, TextAnchor align)
        {
            var go = new GameObject("Text", typeof(RectTransform));
            Rect(go, parent, size, anchor);
            var label = go.AddComponent<Text>();
            label.font = Font;
            label.fontSize = 24;
            label.alignment = align;
            label.horizontalOverflow = HorizontalWrapMode.Overflow;
            label.text = text;
            label.color = Color.white;
            return go;
        }

        private static void Build()
        {
            if (!Settings.RecentItems.Value)
                return;
            canvas = new GameObject("Spool Recent Items");
            Object.DontDestroyOnLoad(canvas);
            var c = canvas.AddComponent<Canvas>();
            c.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvas.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            var group = canvas.AddComponent<CanvasGroup>();
            group.interactable = false;
            group.blocksRaycasts = false;

            title = Label(canvas.transform, new LocalisedString(SpoolPlugin.LanguageSheet, "RECENT_ITEMS_TITLE").ToString(),
                new Vector2(200f, 100f), Anchor + new Vector2(-0.025f, 0.05f), TextAnchor.MiddleCenter);
            title.SetActive(entries.Count > 0);

            int shown = Mathf.Min(entries.Count, Settings.RecentItemsCount.Value);
            for (int i = 0; i < shown; i++)
            {
                var (sprite, text) = entries[entries.Count - 1 - i];
                var row = new GameObject("Item", typeof(RectTransform));
                Rect(row, canvas.transform, new Vector2(200f, 50f), Anchor + new Vector2(0f, -0.06f * i));
                if (sprite)
                {
                    var icon = new GameObject("Icon", typeof(RectTransform));
                    Rect(icon, row.transform, new Vector2(50f, 50f), new Vector2(-0.1f, 0.5f));
                    var image = icon.AddComponent<Image>();
                    image.sprite = sprite;
                    image.preserveAspect = true;
                }
                Label(row.transform, text, new Vector2(400f, 100f), new Vector2(1.1f, 0.5f), TextAnchor.MiddleLeft);
                rows.Add(row);
            }
            canvas.SetActive(!paused);
        }

        [HarmonyPostfix]
        [HarmonyPatch(typeof(HeroController), nameof(HeroController.Start))]
        private static void HeroStartPostfix() => Refresh();

        [HarmonyPostfix]
        [HarmonyPatch(typeof(UIManager), nameof(UIManager.UIGoToPauseMenu))]
        private static void PausePostfix()
        {
            paused = true;
            if (canvas)
                canvas.SetActive(false);
        }

        [HarmonyPostfix]
        [HarmonyPatch(typeof(UIManager), nameof(UIManager.UIClosePauseMenu))]
        private static void UnpausePostfix()
        {
            paused = false;
            if (canvas)
                canvas.SetActive(true);
        }

        private static string Text(LocalisedString s) => s.ToString();

        // ---- item sources ----

        [HarmonyPrefix]
        [HarmonyPatch(typeof(MateriumItem), nameof(MateriumItem.Get))]
        private static void MateriumGet(MateriumItem __instance) => Add(__instance.GetPopupIcon(), __instance.GetPopupName());

        [HarmonyPrefix]
        [HarmonyPatch(typeof(CollectableItem), nameof(CollectableItem.Collect))]
        private static void CollectableCollect(CollectableItem __instance)
        {
            if (__instance is DeliveryQuestItem delivery && delivery.CollectedAmount > 0)
                return;
            Add(__instance.GetUIMsgSprite(), __instance.GetUIMsgName());
        }

        [HarmonyPrefix]
        [HarmonyPatch(typeof(CollectableRelic), nameof(CollectableRelic.Get))]
        private static void RelicGet(CollectableRelic __instance) => Add(__instance.GetUIMsgSprite(), __instance.GetUIMsgName());

        [HarmonyPrefix]
        [HarmonyPatch(typeof(FakeCollectable), nameof(FakeCollectable.Get))]
        private static void FakeGet(FakeCollectable __instance)
        {
            string text = __instance.GetUIMsgName();
            if (text != null && text.StartsWith("!!") && text.EndsWith("!!"))
            {
                if (__instance.name == "Heart Piece")
                    text = Language.Get("INV_NAME_HEART_PIECE_1", "UI");
                else if (__instance.name == "Silk Spool")
                    text = Language.Get("INV_NAME_SPOOL_PIECE_HALF", "UI");
            }
            Add(__instance.GetUIMsgSprite(), text);
        }

        [HarmonyPrefix]
        [HarmonyPatch(typeof(ToolItem), nameof(ToolItem.Unlock))]
        private static void ToolUnlock(ToolItem __instance) => Add(__instance.GetUIMsgSprite(), __instance.GetUIMsgName());

        [HarmonyPrefix]
        [HarmonyPatch(typeof(ToolCrest), nameof(ToolCrest.Unlock))]
        private static void CrestUnlock(ToolCrest __instance) => Add(__instance.GetUIMsgSprite(), Text(__instance.DisplayName));

        [HarmonyPostfix]
        [HarmonyPatch(typeof(ShopItem), nameof(ShopItem.SetPurchased))]
        private static void ShopPurchased(ShopItem __instance)
        {
            if (!__instance.savedItem)
                Add(__instance.ItemSprite, __instance.DisplayName);
        }

        [HarmonyPostfix]
        [HarmonyPatch(typeof(PowerUpGetMsg), nameof(PowerUpGetMsg.Setup))]
        private static void PowerUpSetup(PowerUpGetMsg __instance) =>
            Add(__instance.solidSprite ? __instance.solidSprite.sprite : null, __instance.nameText ? __instance.nameText.text : null);

        [HarmonyPostfix]
        [HarmonyPatch(typeof(SkillGetMsg), nameof(SkillGetMsg.Setup))]
        private static void SkillSetup(ToolItemSkill skill)
        {
            if (skill)
                Add(skill.GetUIMsgSprite(), skill.GetUIMsgName());
        }

        // ---- FSM-driven pickups (generic get-item popup, melodies, crest slots, Silk Hearts, mask shards, spools) ----

        private sealed class Callback : FsmStateAction
        {
            public Action Run;

            public override void OnEnter()
            {
                try
                {
                    Run?.Invoke();
                }
                catch (Exception e)
                {
                    SpoolPlugin.Log.LogWarning($"Recent items: {e.Message}");
                }
                Finish();
            }
        }

        private static bool NameMatches(string name, string target)
        {
            if (name == target)
                return true;
            if (!name.StartsWith(target))
                return false;
            string rest = name.Substring(target.Length);
            return string.IsNullOrWhiteSpace(rest) || rest.TrimStart().StartsWith("(");
        }

        private static string TextOf(GameObject go)
        {
            if (!go)
                return null;
            var tmp = go.GetComponent<TMPro.TMP_Text>();
            if (tmp)
                return tmp.text;
            var old = go.GetComponent<TMProOld.TMP_Text>();
            return old ? old.text : null;
        }

        private static GameObject Child(GameObject go, string path)
        {
            Transform t = go ? go.transform.Find(path) : null;
            return t ? t.gameObject : null;
        }

        private static Sprite SpriteOf(GameObject go)
        {
            var renderer = go ? go.GetComponent<SpriteRenderer>() : null;
            return renderer ? renderer.sprite : null;
        }

        [HarmonyPrefix]
        [HarmonyPatch(typeof(PlayMakerFSM), "Start")]
        private static void FsmStartPrefix(PlayMakerFSM __instance)
        {
            try
            {
                Watch(__instance);
            }
            catch (Exception e)
            {
                SpoolPlugin.Log.LogWarning($"Recent items: {e.Message}");
            }
        }

        private static void Watch(PlayMakerFSM fsm)
        {
            string name = fsm.gameObject.name;
            string fsmName = fsm.FsmName;

            if (fsmName == "Msg Control" && NameMatches(name, "UI Msg Get Item"))
            {
                var state = Fsm.State(fsm, "Stop Up");
                if (state != null)
                    Fsm.Insert(state, new Callback
                    {
                        Run = () =>
                        {
                            string item = fsm.FsmVariables.GetFsmString("Item").Value;
                            if (item == "SilkHeart" || item.StartsWith("Hunter Combo"))
                                return;
                            Add(SpriteOf(Child(fsm.gameObject, "Icon")), TextOf(Child(fsm.gameObject, "Item Name")));
                        },
                    });
            }
            else if (fsmName == "Msg Control" && NameMatches(name, "UI Msg Get Item Melody"))
            {
                var state = Fsm.State(fsm, "Stop Up");
                if (state != null)
                    Fsm.Insert(state, new Callback
                    {
                        Run = () => Add(SpriteOf(Child(fsm.gameObject, "Contents/Icon")), TextOf(Child(fsm.gameObject, "Contents/Item Name"))),
                    });
            }
            else if (fsmName == "Msg Control" && NameMatches(name, "UI Msg Crest Evolve"))
            {
                foreach (string stateName in new[] { "Set Socket 1", "Set Socket 2" })
                {
                    var state = Fsm.State(fsm, stateName);
                    if (state == null)
                        continue;
                    Fsm.Insert(state, new Callback
                    {
                        Run = () =>
                        {
                            var set = state.Actions.OfType<SetGameObject>().FirstOrDefault();
                            if (set == null)
                                return;
                            Add(SpriteOf(Child(set.gameObject.Value, "Pivot/Crest")), Language.Get("UI_MSG_TITLE_EXTRASLOT_NAME", "Tools"));
                        },
                    }, state.Actions.Length);
                }
            }
            else if (fsmName == "Memory Control" && NameMatches(name, "Memory Control"))
            {
                var state = Fsm.State(fsm, "End Scene");
                if (state == null)
                    return;
                foreach (var run in state.Actions.OfType<RunFSM>())
                {
                    if (run.fsmTemplateControl?.fsmTemplate == null || run.fsmTemplateControl.fsmTemplate.name != "memory_scene_control_pre_end_silkheart")
                        continue;
                    Scene scene = fsm.gameObject.scene;
                    Fsm.Insert(state, new Callback
                    {
                        Run = () =>
                        {
                            GameObject heart = scene.GetRootGameObjects().FirstOrDefault(g => g.name == "GameObject");
                            Transform core = heart ? heart.transform.Find("silk_cocoon_core/heart/heart_core_beat") : null;
                            Add(core ? SpriteOf(core.gameObject) : null, Language.Get("MEMORY_MSG_TITLE_SILKHEART", "Prompts"));
                        },
                    }, 1);
                    break;
                }
            }
            else
            {
                Tracker(fsm, "Heart Container Control", "Heart Piece", "Save Collected", "INV_NAME_HEART_PIECE_1");
                Tracker(fsm, "Control", "Silk Spool", "Save", "INV_NAME_SPOOL_PIECE_HALF");
            }
        }

        private static void Tracker(PlayMakerFSM fsm, string fsmName, string prefix, string stateName, string key)
        {
            if (fsm.FsmName != fsmName || !NameMatches(fsm.gameObject.name, prefix))
                return;
            var state = Fsm.State(fsm, stateName);
            if (state == null)
                return;
            Fsm.Insert(state, new Callback
            {
                Run = () =>
                {
                    var marker = fsm.gameObject.GetComponent<SavedItemTrackerMarker>();
                    Sprite icon = marker && marker.items != null && marker.items.Length > 0 ? marker.items[0].GetPopupIcon() : null;
                    Add(icon, Language.Get(key, "UI"));
                },
            });
        }
    }
}
