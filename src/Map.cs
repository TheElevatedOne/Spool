using System;
using System.Collections.Generic;
using GlobalEnums;
using HarmonyLib;
using UnityEngine;

namespace Spool
{
    /// <summary>
    /// Auto map: the current room is mapped as you enter the map, without resting at a bench; optionally without a
    /// quill or the region's map, and optionally the rough map of the current region is shown. Quill and region map
    /// are only lent for the moment the game draws the map; your save keeps its real progress.
    /// </summary>
    [HarmonyPatch]
    internal static class AutoMap
    {
        private struct Lent
        {
            public bool QuillLent;
            public bool HadQuill;
            public int QuillState;
            public List<(string name, bool value)> RegionBools;
        }

        private static Lent quickMapRegion;
        private static Lent inventoryRegion;
        private static bool inventoryMapOpen;
        private static bool colouringZone;

        // ---- settings ----

        private static bool HasRequiredQuill()
        {
            if (Settings.MapWithoutQuill.Value)
                return true;
            PlayerData pd = PlayerData.instance;
            return pd != null && pd.hasQuill && pd.QuillState > 0;
        }

        private static bool RevealRegion => Settings.MapRevealRoughRegion.Value && HasRequiredQuill();
        private static bool MapScene => Settings.MapAutoMapScene.Value && HasRequiredQuill();
        private static bool IgnoreRegionMap => Settings.MapWithoutRegionMap.Value && MapScene;

        private static bool LendQuill =>
            Settings.MapWithoutQuill.Value && (Settings.MapRevealRoughRegion.Value || Settings.MapAutoMapScene.Value);

        // ---- lending quill and region map ----

        private static Lent LendQuillIfNeeded()
        {
            PlayerData pd = PlayerData.instance;
            if (pd == null || !LendQuill)
                return default;
            var lent = new Lent { QuillLent = true, HadQuill = pd.hasQuill, QuillState = pd.QuillState };
            pd.hasQuill = true;
            if (pd.QuillState <= 0)
                pd.QuillState = 1;
            return lent;
        }

        private static void ReturnQuill(Lent lent)
        {
            PlayerData pd = PlayerData.instance;
            if (!lent.QuillLent || pd == null)
                return;
            pd.hasQuill = lent.HadQuill;
            pd.QuillState = lent.QuillState;
        }

        private static Lent LendRegionMapIfNeeded()
        {
            PlayerData pd = PlayerData.instance;
            GameMap.ParentInfo[] parents = CurrentZoneParents();
            if (!RevealRegion || pd == null || parents == null)
                return default;
            var bools = new List<(string, bool)>();
            foreach (GameMap.ParentInfo parent in parents)
            {
                string name = parent?.PlayerDataBool;
                if (string.IsNullOrEmpty(name) || bools.Exists(b => b.Item1 == name))
                    continue;
                bools.Add((name, pd.GetBool(name)));
                pd.SetBool(name, true);
            }
            return new Lent { RegionBools = bools };
        }

        private static void ReturnRegionMap(ref Lent lent)
        {
            PlayerData pd = PlayerData.instance;
            if (lent.RegionBools != null && pd != null)
            {
                foreach ((string name, bool value) in lent.RegionBools)
                    pd.SetBool(name, value);
            }
            lent = default;
        }

        // ---- map data helpers ----

        private static GameMap CurrentMap => GameManager.instance ? GameManager.instance.gameMap : null;

        private static GameMap.ParentInfo[] ZoneParents(GameMap map, int zone)
        {
            if (!map || map.mapZoneInfo == null || zone < 0 || zone >= map.mapZoneInfo.Length)
                return null;
            return map.mapZoneInfo[zone]?.Parents;
        }

        private static int CurrentZone(GameMap map)
        {
            GameManager gm = GameManager.instance;
            if (gm && map && map.mapZoneInfo != null)
            {
                int zone = (int)gm.GetCurrentMapZoneEnum();
                if (zone > 0 && zone < map.mapZoneInfo.Length)
                    return zone;
            }
            return map ? (int)map.GetCurrentMapZone() : -1;
        }

        private static GameMap.ParentInfo[] CurrentZoneParents()
        {
            GameMap map = CurrentMap;
            return ZoneParents(map, CurrentZone(map));
        }

        private static bool Visited(PlayerData pd, string scene) =>
            !string.IsNullOrEmpty(scene) && (pd.scenesVisited.Contains(scene) || pd.scenesMapped.Contains(scene));

        private static bool ParentVisited(GameMap.ParentInfo parent)
        {
            PlayerData pd = PlayerData.instance;
            if (parent == null || pd?.scenesVisited == null || pd.scenesMapped == null)
                return false;
            if (parent.Maps != null)
            {
                foreach (GameMap.ZoneInfo.MapCache map in parent.Maps)
                {
                    if (map != null && Visited(pd, map.SceneName))
                        return true;
                }
            }
            if (!parent.Parent)
                return false;
            foreach (Transform child in parent.Parent.transform)
            {
                if (child.GetComponent<GameMapScene>() && Visited(pd, child.name))
                    return true;
            }
            return false;
        }

        private static bool ZoneVisited(GameMap map, MapZone zone)
        {
            if (!IgnoreRegionMap)
                return false;
            GameMap.ParentInfo[] parents = ZoneParents(map, (int)zone);
            return parents != null && Array.Exists(parents, ParentVisited);
        }

        private static bool IsCurrentZone(GameMap map, MapZone zone) => CurrentZone(map) == (int)zone;

        private static bool ShowZone(GameMap map, MapZone zone) => (RevealRegion && IsCurrentZone(map, zone)) || ZoneVisited(map, zone);

        // ---- mapping the current room ----

        private static void MapCurrentScene()
        {
            GameManager gm = GameManager.instance;
            if (!MapScene || !gm)
                return;
            Lent quill = LendQuillIfNeeded();
            try
            {
                PlayerData pd = PlayerData.instance;
                GameMap map = gm.gameMap;
                if (pd != null && map)
                {
                    map.UpdateCurrentScene();
                    GameMapScene scene = map.currentScene;
                    string name = scene ? scene.name : gm.sceneName;
                    if (!string.IsNullOrEmpty(name) && map.HasMapForScene(name, out _) && map.IsSceneMappable(name))
                    {
                        pd.scenesVisited.Add(name);
                        pd.scenesMapped.Add(name);
                        if (scene)
                            scene.SetMapped();
                    }
                }
                gm.UpdateGameMap();
            }
            finally
            {
                ReturnQuill(quill);
            }
        }

        // ---- quick map ----

        [HarmonyPrefix]
        [HarmonyPatch(typeof(GameMap), nameof(GameMap.TryOpenQuickMap))]
        private static void TryOpenQuickMapPrefix()
        {
            ReturnRegionMap(ref quickMapRegion);
            ReturnQuill(quickMapQuill);
            quickMapQuill = LendQuillIfNeeded();
            quickMapRegion = LendRegionMapIfNeeded();
            MapCurrentScene();
        }

        // Postfix and a static field rather than a finalizer with __state: that combination broke patched methods
        // under MonoDetour's HarmonyX backend. If the call throws, the next open returns both.
        private static Lent quickMapQuill;

        [HarmonyPostfix]
        [HarmonyPatch(typeof(GameMap), nameof(GameMap.TryOpenQuickMap))]
        private static void TryOpenQuickMapPostfix()
        {
            ReturnQuill(quickMapQuill);
            quickMapQuill = default;
        }

        [HarmonyPostfix]
        [HarmonyPatch(typeof(GameMap), nameof(GameMap.CloseQuickMap))]
        private static void CloseQuickMapPostfix() => ReturnRegionMap(ref quickMapRegion);

        // ---- inventory map ----

        private static void OpenInventoryMap()
        {
            inventoryMapOpen = true;
            ReturnRegionMap(ref inventoryRegion);
            Lent quill = LendQuillIfNeeded();
            inventoryRegion = LendRegionMapIfNeeded();
            MapCurrentScene();
            RefreshInventoryMap();
            ReturnQuill(quill);
        }

        private static void CloseInventoryMap()
        {
            ReturnRegionMap(ref inventoryRegion);
            inventoryMapOpen = false;
        }

        private static void RefreshInventoryMap()
        {
            GameMap map = CurrentMap;
            if (!map)
                return;
            map.SetupMap(false);
            foreach (InventoryItemWideMapZone zone in Resources.FindObjectsOfTypeAll<InventoryItemWideMapZone>())
            {
                if (zone)
                    zone.EvaluateUnlocked();
            }
        }

        private static bool IsMapPane(InventoryPaneList list, InventoryPane pane) =>
            list && pane && list.GetPaneIndex(pane) == list.GetPaneIndex("Map");

        [HarmonyPostfix]
        [HarmonyPatch(typeof(InventoryPaneInput), nameof(InventoryPaneInput.GetInventoryInputPressed))]
        private static void GetInventoryInputPressedPostfix(InventoryPaneList.PaneTypes __result)
        {
            if (__result == InventoryPaneList.PaneTypes.Map)
                OpenInventoryMap();
        }

        [HarmonyPrefix]
        [HarmonyPatch(typeof(InventoryPaneList), nameof(InventoryPaneList.BeginPane))]
        private static void BeginPanePrefix(InventoryPaneList __instance, InventoryPane pane)
        {
            if (IsMapPane(__instance, pane))
                OpenInventoryMap();
            else
                CloseInventoryMap();
        }

        [HarmonyPostfix]
        [HarmonyPatch(typeof(InventoryPaneList), nameof(InventoryPaneList.BeginPane))]
        private static void BeginPanePostfix(InventoryPaneList __instance, InventoryPane pane)
        {
            if (IsMapPane(__instance, pane))
                OpenInventoryMap();
        }

        [HarmonyPrefix]
        [HarmonyPatch(typeof(InventoryPaneList), nameof(InventoryPaneList.OnClosingInventory))]
        private static void OnClosingInventoryPrefix() => CloseInventoryMap();

        [HarmonyPostfix]
        [HarmonyPatch(typeof(InventoryMapManager), nameof(InventoryMapManager.OnPaneStart))]
        private static void OnPaneStartPostfix() => OpenInventoryMap();

        [HarmonyPrefix]
        [HarmonyPatch(typeof(InventoryMapManager), nameof(InventoryMapManager.ZoomIn))]
        private static void ZoomInPrefix() => RefreshInventoryMap();

        // ---- what the map shows ----

        [HarmonyPostfix]
        [HarmonyPatch(typeof(PlayerData), nameof(PlayerData.HasAnyMap), MethodType.Getter)]
        private static void HasAnyMapPostfix(ref bool __result)
        {
            if (!__result && (RevealRegion || IgnoreRegionMap))
                __result = true;
        }

        [HarmonyPostfix]
        [HarmonyPatch(typeof(PlayerData), nameof(PlayerData.CanUpdateMap), MethodType.Getter)]
        private static void CanUpdateMapPostfix(ref bool __result)
        {
            if (!__result && (MapScene || RevealRegion))
                __result = true;
        }

        [HarmonyPostfix]
        [HarmonyPatch(typeof(GameMap), nameof(GameMap.HasAnyMapForZone))]
        private static void HasAnyMapForZonePostfix(GameMap __instance, MapZone mapZone, ref bool __result)
        {
            if (!__result && ShowZone(__instance, mapZone))
                __result = true;
        }

        [HarmonyPostfix]
        [HarmonyPatch(typeof(GameMap.ParentInfo), nameof(GameMap.ParentInfo.IsUnlocked), MethodType.Getter)]
        private static void ParentIsUnlockedPostfix(GameMap.ParentInfo __instance, ref bool __result)
        {
            if (__result)
                return;
            GameMap.ParentInfo[] current = CurrentZoneParents();
            bool inCurrentZone = current != null && Array.IndexOf(current, __instance) >= 0;
            if ((RevealRegion && inCurrentZone) || (IgnoreRegionMap && ParentVisited(__instance)))
                __result = true;
        }

        [HarmonyPostfix]
        [HarmonyPatch(typeof(GameMapScene), nameof(GameMapScene.SetNotMapped))]
        private static void SetNotMappedPostfix(GameMapScene __instance)
        {
            if (!__instance)
                return;
            SpriteRenderer renderer = __instance.spriteRenderer ? __instance.spriteRenderer : __instance.GetComponent<SpriteRenderer>();
            if (RevealRegion)
            {
                // Show the rough outline of rooms not mapped yet.
                if (renderer && !renderer.sprite && !__instance.IsMapped && __instance.initialState == GameMapScene.States.Rough
                    && __instance.initialSprite && __instance.fullSprite)
                    renderer.sprite = __instance.initialSprite;
            }
            else if (MapScene && !inventoryMapOpen && renderer)
            {
                renderer.sprite = null;
            }
        }

        [HarmonyPostfix]
        [HarmonyPatch(typeof(InventoryItemWideMapZone), nameof(InventoryItemWideMapZone.IsUnlocked), MethodType.Getter)]
        private static void WideZoneIsUnlockedPostfix(InventoryItemWideMapZone __instance, ref bool __result)
        {
            if (!__result && ShowWideZone(__instance))
                __result = true;
        }

        private static bool ShowWideZone(InventoryItemWideMapZone item)
        {
            GameMap map = CurrentMap;
            if (!item || !map)
                return false;
            foreach (MapZone zone in item.EnumerateMapZones())
            {
                if (ShowZone(map, zone))
                    return true;
            }
            return false;
        }

        [HarmonyPostfix]
        [HarmonyPatch(typeof(InventoryItemWideMapZone), nameof(InventoryItemWideMapZone.UpdateColor))]
        private static void WideZoneUpdateColorPostfix(InventoryItemWideMapZone __instance)
        {
            if (colouringZone || !ShowWideZone(__instance))
                return;
            if (!__instance.gameObject.activeSelf)
                __instance.gameObject.SetActive(true);
            if (TryGetZoneColour(__instance, out Color colour))
            {
                __instance.initialColor = colour;
                __instance.initialLabelColor = colour;
            }
            colouringZone = true;
            try
            {
                __instance.UpdateColor();
            }
            finally
            {
                colouringZone = false;
            }
            SpriteRenderer sprite = __instance.sprite;
            if (!sprite)
                return;
            sprite.enabled = true;
            Color c = sprite.color;
            c.a = 1f;
            sprite.color = c;
            __instance.EvaluateAutoNav();
        }

        private static bool TryGetZoneColour(InventoryItemWideMapZone item, out Color colour)
        {
            colour = Color.white;
            GameMap map = CurrentMap;
            PlayerData pd = PlayerData.instance;
            if (!map || pd == null)
                return false;
            foreach (MapZone zone in item.EnumerateMapZones())
            {
                GameMap.ParentInfo[] parents = ZoneParents(map, (int)zone);
                if (parents == null)
                    continue;
                foreach (GameMap.ParentInfo parent in parents)
                {
                    if (parent?.Maps == null)
                        continue;
                    foreach (GameMap.ZoneInfo.MapCache cache in parent.Maps)
                    {
                        if (cache != null && Visited(pd, cache.SceneName) && TryGetSceneColour(cache.GameMapScene, out colour))
                            return true;
                    }
                }
            }
            return false;
        }

        private static bool TryGetSceneColour(GameMapScene scene, out Color colour)
        {
            colour = Color.white;
            if (!scene)
                return false;
            if (scene.initialColor.a > 0f)
            {
                colour = scene.initialColor;
                colour.a = 1f;
                return true;
            }
            SpriteRenderer renderer = scene.spriteRenderer ? scene.spriteRenderer : scene.GetComponent<SpriteRenderer>();
            if (!renderer)
                return false;
            colour = renderer.color;
            colour.a = 1f;
            return true;
        }
    }
}
