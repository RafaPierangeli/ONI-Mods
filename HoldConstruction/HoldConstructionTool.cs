using System;
using System.Collections.Generic;
using HarmonyLib;
using PeterHan.PLib.Actions;
using PeterHan.PLib.Detours;
using PeterHan.PLib.UI;
using STRINGS;
using STRINGS.MOD_HOLDCONSTRUCTION;
using UnityEngine;

namespace HoldConstruction
{
    public static class HoldConstructionStrings
    {
        public const string TOOL_ICON_NAME = "HOLDCONSTRUCTION.TOOL.HOLDCONSTRUCTIONTOOL.ICON";
        public const string PLACE_ICON_NAME = "HOLDCONSTRUCTION.TOOL.HOLDCONSTRUCTIONTOOL.PLACER";
    }

    public static class HoldConstructionSprites
    {
        private static bool spritesLoaded;
        private static Sprite TOOL_ICON;
        private static Sprite PLACE_ICON;

        public static Sprite GetToolIcon()
        {
            LoadSprites();
            return TOOL_ICON;
        }

        public static Sprite GetPlaceIcon()
        {
            LoadSprites();
            return PLACE_ICON;
        }

        private static void LoadSprites()
        {
            if (spritesLoaded)
            {
                return;
            }
            try
            {
                TOOL_ICON = PUIUtils.LoadSprite("HoldConstruction.holdconstruction.png");
                if (TOOL_ICON != null)
                {
                    TOOL_ICON.name = HoldConstructionStrings.TOOL_ICON_NAME;
                }
                PLACE_ICON = PUIUtils.LoadSprite("HoldConstruction.holdconstructionplace.png");
                if (PLACE_ICON != null)
                {
                    PLACE_ICON.name = HoldConstructionStrings.PLACE_ICON_NAME;
                }
            }
            catch (ArgumentException e)
            {
                Debug.LogWarning("[HoldConstruction] Falha ao carregar sprites: " + e.Message);
            }
            spritesLoaded = true;
        }
    }

    public static class HoldConstructionToolAction
    {
        private const string IDENTIFIER = "HoldConstructionTool";

        private static readonly PActionManager Manager = new PActionManager();

        private static PAction action;

        public static Action KAction
        {
            get
            {
                Register();
                return (action != null) ? action.GetKAction() : PAction.MaxAction;
            }
        }

        public static void Register()
        {
            if (action == null)
            {
                action = Manager.CreateAction(
                    IDENTIFIER,
                    ACTIONS.HOLD_CONSTRUCTION.NAME,
                    new PKeyBinding(KKeyCode.C, Modifier.Shift));
            }
        }
    }

    public class HoldConstructionHover : HoverTextConfiguration
    {
        public override void UpdateHoverElements(List<KSelectable> selected)
        {
            HoverTextScreen screen = HoverTextScreen.Instance;
            if (screen == null)
            {
                return;
            }
            HoverTextDrawer drawer = screen.BeginDrawing();
            drawer.BeginShadowBar(false);
            drawer.DrawText(ACTIONS.HOLD_CONSTRUCTION.NAME, ToolTitleTextStyle);
            ActionName = ACTIONS.HOLD_CONSTRUCTION.NAME;
            DrawInstructions(screen, drawer);
            drawer.EndShadowBar();
            drawer.EndDrawing();
        }
    }

    public class HoldConstructionTool : DragTool
    {
        public static HoldConstructionTool Instance;

        private static readonly IDetouredField<DragTool, GameObject> AREA_VISUALIZER =
            PDetours.DetourField<DragTool, GameObject>("areaVisualizer");
        private static readonly IDetouredField<DragTool, GameObject> AREA_VISUALIZER_TEXT_PREFAB =
            PDetours.DetourField<DragTool, GameObject>("areaVisualizerTextPrefab");
        private static readonly IDetouredField<DragTool, Texture2D> BOX_CURSOR =
            PDetours.DetourField<DragTool, Texture2D>("boxCursor");
        private static readonly IDetouredField<InterfaceTool, Texture2D> CURSOR =
            PDetours.DetourField<InterfaceTool, Texture2D>(nameof(cursor));

        private bool visualsReady;
        private SpriteRenderer ghostSpriteRenderer;

        private static readonly Color NormalColor = new Color32(255, 172, 52, 255);   // laranja do jogo (placer)
private static readonly Color ReleaseColor = new Color32(255, 110, 110, 255); // vermelho suave

//private static readonly Color ReleaseColor = new Color32(180, 80, 220, 255);

        public bool ReleaseMode;

        protected override void OnPrefabInit()
        {
            base.OnPrefabInit();
            Instance = this;

            HoldConstructionHover hover = gameObject.AddComponent<HoldConstructionHover>();
            HoverTextConfiguration_Patches.AuxData hoverAux = hover.GetAuxData(true);
            if (hoverAux != null)
            {
                hoverAux.altText = ACTIONS.HOLD_CONSTRUCTION.NAME_OFF;
            }

            SetupVisuals();
        }

        protected override void OnActivateTool()
        {
            base.OnActivateTool();
            SetupVisuals();
            UpdateColors();
        }

        protected override void OnCleanUp()
        {
            Instance = null;
            base.OnCleanUp();
        }

        private void SetupVisuals()
        {
            if (visualsReady)
            {
                return;
            }

            DragTool template = FindTemplate();
            if (template != null)
            {
                if (cursor == null)
                {
                    cursor = CURSOR.Get(template);
                    if (cursor != null && BOX_CURSOR.Get(this) == null)
                    {
                        BOX_CURSOR.Set(this, cursor);
                    }
                }

                if (AREA_VISUALIZER.Get(this) == null)
                {
                    GameObject avTemplate = AREA_VISUALIZER.Get(template);
                    if (avTemplate != null)
                    {
                        GameObject areaVisualizer = Util.KInstantiate(avTemplate, gameObject,
                            "HoldConstructionToolAreaVisualizer");
                        areaVisualizer.SetActive(false);
                        AREA_VISUALIZER.Set(this, areaVisualizer);
                        AREA_VISUALIZER_TEXT_PREFAB.Set(this, AREA_VISUALIZER_TEXT_PREFAB.Get(template));
                        areaVisualizerSpriteRenderer = areaVisualizer.GetComponent<SpriteRenderer>();
                    }
                }
            }

            if (visualizer == null)
            {
                visualizer = new GameObject("HoldConstructionToolVisualizer");

                GameObject offs = new GameObject("HoldConstructionToolOffset");
                Transform offsTransform = offs.transform;
                offsTransform.SetParent(visualizer.transform);
                offsTransform.SetLocalPosition(new Vector3(0f, Grid.HalfCellSizeInMeters, 0f));
                offs.SetLayerRecursively(LayerMask.NameToLayer("Overlay"));

                SpriteRenderer sr = offs.AddComponent<SpriteRenderer>();
                Sprite place = HoldConstructionSprites.GetPlaceIcon();
                if (place != null)
                {
                    sr.sprite = place;
                    sr.color = NormalColor;
                    sr.enabled = true;
                    ghostSpriteRenderer = sr;

                    float widthInM = place.texture.width / place.pixelsPerUnit;
                    float scaleWidth = Grid.CellSizeInMeters / widthInM;
                    offsTransform.localScale = new Vector3(scaleWidth, scaleWidth, 1f);
                }

                visualizer.SetActive(false);
            }

            visualsReady = cursor != null
                && AREA_VISUALIZER.Get(this) != null
                && visualizer != null;
        }

        private void UpdateColors()
        {
            Color color = ReleaseMode ? ReleaseColor : NormalColor;
            if (ghostSpriteRenderer != null)
            {
                ghostSpriteRenderer.color = color;
            }
            if (areaVisualizerSpriteRenderer != null)
            {
                areaVisualizerSpriteRenderer.color = color;
            }
        }

        private static DragTool FindTemplate()
        {
            DragTool template = FindToolByName("SweepTool");
            if (template == null)
            {
                template = DisinfectTool.Instance;
            }
            if (template == null)
            {
                template = DeconstructTool.Instance;
            }
            return template;
        }

        private static DragTool FindToolByName(string typeName)
        {
            PlayerController pc = PlayerController.Instance;
            if (pc != null && pc.tools != null)
            {
                for (int i = 0; i < pc.tools.Length; i++)
                {
                    InterfaceTool t = pc.tools[i];
                    if (t is DragTool dt && dt != null && dt.GetType().Name == typeName)
                    {
                        return dt;
                    }
                }
            }
            return null;
        }

        protected override string GetConfirmSound()
        {
            return "Tile_Confirm";
        }

        protected override string GetDragSound()
        {
            return "Tile_Drag";
        }

        public override void OnKeyDown(KButtonEvent e)
        {
            if (!e.Consumed && e.TryConsume(global::Action.AlternateView))
            {
                ReleaseMode = true;
                UpdateColors();
            }
            base.OnKeyDown(e);
        }

        public override void OnKeyUp(KButtonEvent e)
        {
            if (!e.Consumed && e.TryConsume(global::Action.AlternateView))
            {
                ReleaseMode = false;
                UpdateColors();
            }
            base.OnKeyUp(e);
        }

        protected override void OnDragTool(int cell, int distFromOrigin)
        {
            if (!Grid.IsValidCell(cell))
            {
                return;
            }
            for (int i = 0; i < 45; i++)
            {
                GameObject go = Grid.Objects[cell, i];
                if (go == null)
                {
                    continue;
                }
                KPrefabID prefab = go.GetComponent<KPrefabID>();
                if (prefab == null || !prefab.HasTag(GameTags.UnderConstruction))
                {
                    continue;
                }
                Constructable constructable = go.GetComponent<Constructable>();
                if (constructable == null)
                {
                    continue;
                }
                Constructable_Patches.AuxData auxData = constructable.GetAuxData(true);
                if (auxData == null)
                {
                    continue;
                }
                if (ReleaseMode)
                {
                    auxData.OnPressUnhold();
                }
                else
                {
                    auxData.OnPressHold();
                }
            }
        }
    }

    [HarmonyPatch(typeof(PlayerController), "OnPrefabInit")]
    public static class PlayerController_OnPrefabInit_Patch
    {
        internal static void Postfix(PlayerController __instance)
        {
            List<InterfaceTool> tools = new List<InterfaceTool>(__instance.tools);
            GameObject go = new GameObject(nameof(HoldConstructionTool));
            HoldConstructionTool tool = go.AddComponent<HoldConstructionTool>();
            tools.Add(tool);
            __instance.tools = tools.ToArray();
        }
    }

    [HarmonyPatch(typeof(ToolMenu), "CreateBasicTools")]
    public static class ToolMenu_CreateBasicTools_Patch
    {
        internal static void Postfix(ToolMenu __instance)
        {
            // Registra o ícone no banco de sprites do jogo AQUI, quando Assets.Sprites
            // já está populado (no OnLoad ele ainda é null -> NullReferenceException).
            RegisterToolIcon();

            __instance.basicTools.Add(ToolMenu.CreateToolCollection(
                ACTIONS.HOLD_CONSTRUCTION.NAME,
                 HoldConstructionStrings.TOOL_ICON_NAME,
                //"action_rocket_restriction_controlled",
                HoldConstructionToolAction.KAction,
                nameof(HoldConstructionTool),
                ACTIONS.HOLD_CONSTRUCTION.TOOLTIP,
                false));
        }

        private static void RegisterToolIcon()
        {
            try
            {
                Sprite toolIcon = HoldConstructionSprites.GetToolIcon();
                if (toolIcon != null && Assets.Sprites != null &&
                    !Assets.Sprites.ContainsKey(toolIcon.name))
                {
                    Assets.Sprites.Add(toolIcon.name, toolIcon);
                }
            }
            catch (Exception e)
            {
                Debug.LogWarning("[HoldConstruction] Falha ao registrar ícone: " + e.Message);
            }
        }
    }
}