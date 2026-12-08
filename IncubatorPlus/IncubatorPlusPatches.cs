using System;
using HarmonyLib;
using UnityEngine;
using System.Reflection;
using System.Collections.Generic;
using Klei.AI;
using System.Linq;
using Database;



namespace IncubatorPlus
{

    [HarmonyPatch(typeof(Db), "Initialize")]
		internal static class DoubleCotRoomDbPatch
		{
			private static bool patched;

			private static void Postfix()
			{
				if (patched) return;
				patched = true;

				try
				{
					RoomTypes roomTypes = Db.Get().RoomTypes;
					RoomType ours = IncubatorRoom.Get();
					roomTypes.Add(ours);

				}
				catch (Exception e)
				{
					Debug.LogError("[IncubatorPlus] falha no postfix do Db: " + e);
				}
			}
		}


    [HarmonyPatch(typeof(EggIncubatorConfig))]
    [HarmonyPatch("ConfigureBuildingTemplate")]
    public static class EggIncubatorConfig_Patch
    {
        public static void Postfix(ref GameObject go)
        {
            go.AddComponent<Eggbutton>();
            go.GetComponent<KPrefabID>().AddTag(IncubatorRoomConstraints.IncubatorRoom, false);
        }
    }

    [HarmonyPatch(typeof(EggIncubator))]
    [HarmonyPatch("StoreBaby")]
    public static class EggIncubator_Patch
    {
        public static void Postfix(ref EggIncubator __instance)
        {
            Eggbutton component = __instance.gameObject.GetComponent<Eggbutton>();
            bool autoremove = component.autoremove;
            if (autoremove)
            {
                bool flag = EggIncubator_Patch.fi == null;
                if (flag)
                {
                    Type typeFromHandle = typeof(EggIncubator);
                    BindingFlags bindingAttr = BindingFlags.Instance | BindingFlags.NonPublic;
                    EggIncubator_Patch.fi = typeFromHandle.GetField("storage", bindingAttr);
                }
                Storage storage = EggIncubator_Patch.fi.GetValue(__instance) as Storage;
                storage.DropAll(false, false, default(Vector3), true, null);
            }
        }
        public static FieldInfo fi;
    }

    [HarmonyPatch(typeof(ModifierSet))]
    [HarmonyPatch("Initialize")]
    public static class ModifierSet_Initialize_Patch
    {
        public static void Postfix(ModifierSet __instance)
        {
            List<Effect> effects = IncubatorPlusEffects.GenerateEffectsList();
            foreach (Effect e in effects)
            {
                __instance.effects.Add(e);
            }

            Effect effect = __instance.effects.Get("EggSong");
            if (effect == null)
            {
                return;
            }

            AttributeModifier attributeModifier = effect.SelfModifiers.FirstOrDefault<AttributeModifier>();
            if (attributeModifier == null)
            {
                return;
            }
            attributeModifier.Reconstruct(Db.Get().Amounts.Incubation.deltaAttribute.Id, 0.0333334f, STRINGS.CREATURES.MODIFIERS.INCUBATOR_SONG.NAME, false, false, true);

            Effect effect2 = __instance.effects.Get("EggHug");
            if (effect2 == null)
            {
                return;
            }

            AttributeModifier attributeModifier2 = effect2.SelfModifiers.FirstOrDefault<AttributeModifier>();
            if (attributeModifier2 == null)
            {
                return;
            }
            attributeModifier2.Reconstruct(Db.Get().Amounts.Incubation.deltaAttribute.Id, 0.016666668f, STRINGS.CREATURES.MODIFIERS.EGGHUG.NAME, false, false, true);
        }
    }

    [HarmonyPatch(typeof(EggIncubator), nameof(EggIncubator.Sim1000ms))]
    public static class EggIncubator_Sim1000ms_Patch
    {
        public static void Postfix(EggIncubator __instance)
            => IncubatorBoost.Refresh(__instance);
    }

    [HarmonyPatch(typeof(IncubatorMonitor), nameof(IncubatorMonitor.InitializeStates))]
    public static class IncubatorMonitor_InitializeStates_Patch
    {
        public static void Postfix(IncubatorMonitor __instance)
            => __instance.not.Enter(smi => IncubatorBoost.Strip(smi.gameObject));
    }


}