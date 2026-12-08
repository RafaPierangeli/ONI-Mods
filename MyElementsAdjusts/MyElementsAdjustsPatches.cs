using System.Collections.Generic;
using HarmonyLib;
using System.Linq;

namespace MyElementsAdjusts
{

    //patch do abisalito
    [HarmonyPatch(typeof(ElementLoader))]
    [HarmonyPatch("Load")]
    public static class Elements_Patch
    {
        public static void Postfix()
        {
            Element element = ElementLoader.FindElementByName("SuperInsulator");
            element.thermalConductivity = 0f;
            Element element2 = ElementLoader.FindElementByName("Katairite");
            Element element3 = ElementLoader.FindElementByHash(SimHashes.SedimentaryRock);
            element2.thermalConductivity = 0f;
            element2.oreTags = element3.oreTags;
            Element element4 = ElementLoader.FindElementByHash(SimHashes.Lead);
            element4.radiationAbsorptionFactor = 10f;
            Element element5 = ElementLoader.FindElementByHash(SimHashes.ContaminatedOxygen);
			if (element5 != null)
			{
				element5.molarMass = 18f;
			}
            Element element6 = ElementLoader.FindElementByHash(SimHashes.Hydrogen);
            element6.lowTemp = 23f;
            Element element7 = ElementLoader.FindElementByHash(SimHashes.LiquidHydrogen);
            element7.highTemp = 23f;
            // Element element8 = ElementLoader.FindElementByHash(SimHashes.RockGas);
            // element8.lowTemp = 3630f;
            Element element9 = ElementLoader.FindElementByHash(SimHashes.Magma);
            element9.highTemp = 3630f;
        }
    }

    // patch petroleum not break teh pipe
    [HarmonyPatch(typeof(ConduitFlow), "MeltConduitContents")] //"DoStateTransition")], old name prior to harmony 2.0 update
    public class PetroleumDoesntBreakPipes_Patch
    {
        static bool Prefix(int conduit_idx, ConduitFlow __instance)
        {
            if (__instance.soaInfo.GetConduit(conduit_idx).GetContents(__instance).element != SimHashes.CrudeOil)
            {
                return true; //not crude oil, evaporate and damage pipes as usual
            }
            ConduitFlow.ConduitContents contents = __instance.soaInfo.GetConduit(conduit_idx).GetContents(__instance);
            contents.element = SimHashes.Petroleum; //set new pipe contents to petrol
            __instance.soaInfo.GetConduit(conduit_idx).SetContents(__instance, contents);

            return false; //skip original method which breaks pipe and dumps on floor
        }
    }


    //patch hach dont eat meat
    [HarmonyPatch(typeof(BaseHatchConfig),"FoodDiet")]
    public class HatchesDontEatMeat_Patch
    {
        static void Postfix(ref List<Diet.Info> __result)
        {

            for (int i = 0; i < __result.Count; i++) //iterates through list of items on diet list 'fooddiet' which includes non-mineral foods
            {
                if (__result[i].consumedTags.First().ToString() == "Meat") //this tag system is pretty confusing
                {
                    __result.RemoveAt(i);
                }
                
            }
        }
    }

}