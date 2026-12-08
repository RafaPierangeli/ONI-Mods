using HarmonyLib;
using UnityEngine;
using System.Reflection;
using UtilLibs.BuildingPortUtils; 

namespace HighFridgeUpgrade
{

    [HarmonyPatch]
    public static class Patch_HightechBigFridge_GasInput
    
    {

        [HarmonyTargetMethod]
        public static MethodBase TargetMethod()
        {
            return AccessTools.Method("RonivansLegacy_ChemicalProcessing.Content.Defs.Buildings.DupesRefrigeration.HightechBigFridgeConfig:DoPostConfigureComplete");
        }

        [HarmonyPostfix]
        public static void Postfix(GameObject go)
        {
            if (go == null) return;

            Storage gasStorage = BuildingTemplates.CreateDefaultStorage(go, true);
            gasStorage.SetDefaultStoredItemModifiers(Storage.StandardSealedStorage);
            gasStorage.capacityKg = 0.5f; 
            gasStorage.allowItemRemoval = true;
			gasStorage.showInUI = true;
            PortDisplayInput customGasPort2 = new PortDisplayInput(ConduitType.Gas, new CellOffset(0, 0));
            
            PortConduitConsumer gasConsumer = go.AddOrGet<PortConduitConsumer>();
            gasConsumer.storage = gasStorage; 
            gasConsumer.conduitType = ConduitType.Gas;
            gasConsumer.ignoreMinMassCheck = true;
            gasConsumer.forceAlwaysSatisfied = true;
            gasConsumer.SkipSetOperational = true;
            gasConsumer.capacityTag = HighTechFridgeTags.SterilizedGas; 
            gasConsumer.capacityKG = gasStorage.capacityKg;
            gasConsumer.wrongElementResult = ConduitConsumer.WrongElementResult.Destroy;
            gasConsumer.AssignPort(customGasPort2);

            PortDisplayController portDisplayController = go.AddOrGet<PortDisplayController>();
            portDisplayController.Init(go);
            if (portDisplayController != null)
            {
                portDisplayController.AssignPort(go, customGasPort2);
            }

            go.AddComponent<HightechGasSterilizer>();
        }
}
    
}
