using HarmonyLib;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;
using KMod;
using KSerialization;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using System.Reflection;
using System;
using System.Reflection.Emit;
using System.Linq;

namespace MoreResourceList
{
    public class MoreResourceListPatches : UserMod2 //mod loading class
    {

        public override void OnAllModsLoaded(Harmony harmony, IReadOnlyList<Mod> mods)
        {
            foreach (Mod mod in mods)
            {
                if ((mod.staticID == "PeterHan.CritterInventory") && mod.IsActive())
                {
                    //Debug.Log("Pinned Resource List Extended: Critter Inventory Mod found!");
                    DazStatics.CritterInventoryInstalled = true;
                }
                if (mod.staticID == "DazRscListSort")
                {
                    //Debug.Log("Pinned Resource List Extended Version " + mod.packagedModInfo.version + " (By Diazo)");
                }
            }

            if (DazStatics.CritterInventoryInstalled)
            {
                try
                {
                    // 1) Remove os SetAsLastSibling do Critter em PopulatePinnedRows (a ordem fica com o SortRscList)
                    Type critPinMng = AccessTools.TypeByName("PeterHan.CritterInventory.NewResourceScreen.PinnedCritterManager");
                    MethodInfo populate = critPinMng == null ? null : AccessTools.Method(critPinMng, "PopulatePinnedRows");
                    if (populate != null)
                    {
                        harmony.Patch(populate, transpiler: new HarmonyMethod(typeof(ManualPatches), nameof(ManualPatches.CritterInvRemoveSetLastSiblingTranspiler)));
                    }
                    else
                    {
                        //Debug.LogWarning("Pinned Resource List Extended: PopulatePinnedRows não encontrado. Ordenação de criaturas fica com o Critter Inventory.");
                    }

                    // 2) Patch em SyncRows: mantido como estava, pois é o que faz o painel atualizar
                    MethodInfo syncRows = typeof(PinnedResourcesPanel).GetMethod("SyncRows", BindingFlags.NonPublic | BindingFlags.Instance);
                    if (syncRows != null)
                    {
                        harmony.Patch(syncRows, transpiler: new HarmonyMethod(typeof(ManualPatches), nameof(ManualPatches.BaseGamePinnedResourceWindow)));
                    }

                    // 3) Fixados de criaturas por aba: o Prefix substitui GetPinnedSpecies pelo conjunto da aba ativa
                    Type critInv = AccessTools.TypeByName("PeterHan.CritterInventory.CritterInventory");
                    MethodInfo getPinned = critInv == null ? null : AccessTools.Method(critInv, "GetPinnedSpecies");
                    if (getPinned != null)
                    {
                        harmony.Patch(getPinned, prefix: new HarmonyMethod(typeof(ManualPatches), nameof(ManualPatches.CritterGetPinnedPrefix)));
                    }
                    else
                    {
                        Debug.LogWarning("Pinned Resource List Extended: GetPinnedSpecies não encontrado. Fixados de criaturas ficarão globais.");
                    }

                    DazStatics.CritInvInitReflection();
                }
                catch (Exception e)
                {
                    Debug.LogError("Pinned Resource List Extended: falha ao integrar com Critter Inventory: " + e);
                }
            }
        }

        public static class ManualPatches
        {

            // Substitui GetPinnedSpecies(type) pelo conjunto de fixados de criaturas da aba ativa.
            // O campo "pinned" do Critter não é alterado, então o save fica como no vanilla.
            public static bool CritterGetPinnedPrefix(int type, ref ISet<Tag> __result)
            {
                if (type < 0 || type > 2)
                {
                    return true;
                }
                ClusterManager cm = ClusterManager.Instance;
                if (cm == null || cm.activeWorld == null)
                {
                    return true;
                }
                DazRscListSortData ds = cm.activeWorld.GetComponent<DazRscListSortData>();
                if (ds == null)
                {
                    return true;
                }
                __result = ds.CritterPinSet(ds.CurrentHdrButton, type);
                return false;
            }

            public static IEnumerable<CodeInstruction> BaseGamePinnedResourceWindow(IEnumerable<CodeInstruction> instructions, ILGenerator il)
            {
                //Debug.Log("Daz patch2 start");
                int i = 0;
                foreach (CodeInstruction ci in instructions)
                {
                    //Debug.Log("Daz syncrows instructsion " + i + "?" + ci.ToString());
                    i++;

                }
                //Debug.Log("Daz patch2 end");
                return instructions;
            }
            // Troca cada SetAsLastSibling do Critter por Pop. A busca é pelo método, não por índice.
            public static IEnumerable<CodeInstruction> CritterInvRemoveSetLastSiblingTranspiler(IEnumerable<CodeInstruction> instructions)
            {
                MethodInfo setLast = AccessTools.Method(typeof(Transform), nameof(Transform.SetAsLastSibling));
                var matcher = new CodeMatcher(instructions);
                matcher.MatchStartForward(new CodeMatch(ci => ci.Calls(setLast)));
                while (matcher.IsValid)
                {
                    matcher.SetInstruction(new CodeInstruction(OpCodes.Pop));
                    matcher.MatchStartForward(new CodeMatch(ci => ci.Calls(setLast)));
                }
                return matcher.InstructionEnumeration();
            }
        }
        [HarmonyPatch(typeof(Game), "OnSpawn")]
        public static class Game_OnSpawn_Patch
        {
            public static void Postfix()
            {
                DazStatics.OnGameSpawn();

            }
        }
        [HarmonyPatch(typeof(Game), "OnDestroy")]
        public static class Game_OnDestroy_Patch
        {
            public static void Prefix()
            {
                DazStatics.OnGameDeSpawn();
            }
        }
        [HarmonyPatch(typeof(WorldInventory), "OnPrefabInit")]
        public static class WorldInventory_OnPrefabInit_Patch
        {

            //add our primary data storage object, needs to happen here so it exists in game world at load time, UI objects are created after game load.
            internal static void Postfix(WorldInventory __instance)
            {
                MoreResourceList.DazRscListSortData dStore = __instance.gameObject.AddOrGet<MoreResourceList.DazRscListSortData>(); //looks like WorldInventory is destroyed when game ends and return to Main Menu, so starting a new game instantiates a new instance of DazRscListSortData without having to code resetting to defaults on return to Main Menu
            }
        }

        public override void OnLoad(Harmony harmony)
        {
            base.OnLoad(harmony); //tell ONI my mod exists
        }

        [HarmonyPatch(typeof(SaveLoadRoot), "LoadInternal")]
public static class SaveLoadRoot_LoadInternal_Patch
{
    // O Clustercraft cria o WorldInventory só depois do snapshot de componentes do SaveLoadRoot.
    // Adiciona o componente antes da desserialização para o jogo aplicar os dados salvos do foguete.
    public static void Prefix(GameObject gameObject)
    {
        if (gameObject == null || gameObject.GetComponent<Clustercraft>() == null)
        {
            return;
        }
        gameObject.AddOrGet<MoreResourceList.DazRscListSortData>();
    }
}

        // [HarmonyPatch(typeof(PinnedResourcesPanel))]
        // [HarmonyPatch("OnSpawn")]
        // public class PinnedRscPanelPatchOnSpawn
        // {

        //     //hook PinnedResourcePanel for the UI objects being added.
        //     //use PostFix as no changes to panel, just adding stuff
        //     public static void Postfix(Dictionary<Tag, PinnedResourcesPanel.PinnedResourceRow> ___rows)
        //     {
        //         DazStatics.SetupButton(PinnedResourcesPanel.Instance.headerButton.gameObject, 1, 55); //setup the 5 Page buttons on the header
        //         DazStatics.SetupButton(PinnedResourcesPanel.Instance.headerButton.gameObject, 2, 71);
        //         DazStatics.SetupButton(PinnedResourcesPanel.Instance.headerButton.gameObject, 3, 87);
        //         DazStatics.SetupButton(PinnedResourcesPanel.Instance.headerButton.gameObject, 4, 103);
        //         DazStatics.SetupButton(PinnedResourcesPanel.Instance.headerButton.gameObject, 5, 119);
        //         DazStatics.SetupSortButton(PinnedResourcesPanel.Instance.headerButton.gameObject, 35);
        //         if (ClusterManager.Instance.activeWorld.GetComponent<MoreResourceList.DazRscListSortData>().CurrentHdrButton == 0) //this will only be hit the first time the mod is loaded into a game, so set to first page, otherwise last display page will populate this field on game load, use that if present.
        //         {
        //             ClusterManager.Instance.activeWorld.GetComponent<MoreResourceList.DazRscListSortData>().CurrentHdrButton = 1;
        //         }
        //         ClusterManager.Instance.activeWorld.GetComponent<MoreResourceList.DazRscListSortData>().Initialise(ClusterManager.Instance.activeWorldId); //call primary data object for setup
        //         DazStatics.GameStartDataLoad();
        //         DazStatics.RscListRefreshHeader(); //now have loaded, refresh button colors

        //         DazStatics.SyncRows(___rows); //link rows object to primary data store
        //         DazStatics.PinnedResourceWindowOnSpawnComplete = true;
        //         //Debug.Log("Daz pinnedreswin onspawn");
        //     }
        // }

        [HarmonyPatch(typeof(PinnedResourcesPanel))]
        [HarmonyPatch("OnSpawn")]
        public class PinnedRscPanelPatchOnSpawn
        {
            public static void Postfix(Dictionary<Tag, PinnedResourcesPanel.PinnedResourceRow> ___rows)
            {
                if (ClusterManager.Instance == null || ClusterManager.Instance.activeWorld == null)
                {
                    return;
                }

                DazStatics.SetupButton(PinnedResourcesPanel.Instance.headerButton.gameObject, 1, 55);
                DazStatics.SetupButton(PinnedResourcesPanel.Instance.headerButton.gameObject, 2, 71);
                DazStatics.SetupButton(PinnedResourcesPanel.Instance.headerButton.gameObject, 3, 87);
                DazStatics.SetupButton(PinnedResourcesPanel.Instance.headerButton.gameObject, 4, 103);
                DazStatics.SetupButton(PinnedResourcesPanel.Instance.headerButton.gameObject, 5, 119);
                DazStatics.SetupSortButton(PinnedResourcesPanel.Instance.headerButton.gameObject, 35);

                DazRscListSortData data = ClusterManager.Instance.activeWorld.FindOrAddComponent<DazRscListSortData>();
                if (data.CurrentHdrButton == 0)
                {
                    data.CurrentHdrButton = 1;
                }

                try
                {
                    data.Initialise(ClusterManager.Instance.activeWorldId);
                    DazStatics.GameStartDataLoad();
                    DazStatics.RscListRefreshHeader();
                    DazStatics.SyncRows(___rows);
                    DazStatics.PinnedResourceWindowOnSpawnComplete = true;
                }
                catch (Exception e)
                {
                    Debug.LogError("Pinned Resource List Extended: falha ao iniciar dados do painel: " + e);
                }
            }
        }


        [HarmonyPatch(typeof(PinnedResourcesPanel))]
        [HarmonyPatch("SortRows")]
        public class PinnedRscPanelPatchSortRows
        {
            //primary worker method of the mod, this is called every 1000ms by Klei, note total replacement means any other mod touching this method will need compatibility probably
            public static bool Prefix(PinnedResourcesPanel __instance, Dictionary<Tag, PinnedResourcesPanel.PinnedResourceRow> ___rows)
            {
                
                DazStatics.SortRscList(___rows); //still use method as trigger, passing base game items for processing, entries in list from mods are not passed here
                
                return false;
            }
        }
    }
}