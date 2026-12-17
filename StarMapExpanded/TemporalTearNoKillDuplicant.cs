using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using UnityEngine;

namespace StarMapExpanded
{
    internal static class TemporalTearNoKillDuplicant
    {
        /// <summary>m_hasConsumedCraft e privado; cacheado uma vez.</summary>
        private static readonly FieldInfo ConsumedField =
            AccessTools.Field(typeof(TemporalTear), "m_hasConsumedCraft");

        internal static bool Enabled
        {
            get
            {
                ModOptions cfg = ModSettings.Current;
                return cfg != null && cfg.RescueTearCrew;
            }
        }

        internal static void MarkConsumed(TemporalTear tear)
        {
            if (tear == null || ConsumedField == null) return;
            try
            {
                ConsumedField.SetValue(tear, true);
            }
            catch (Exception e)
            {
                UnityEngine.Debug.LogWarning(StarMapExpandedMod.LOG_PREFIX
                    + "[TEAR] m_hasConsumedCraft inacessivel: " + e.Message
                    + " - a conquista de vitoria pode nao ser validada.");
            }
        }

        /// <summary>Tripulantes andando no interior do foguete.</summary>
        internal static int CountWalking(Clustercraft craft, List<string> names)
        {
            if (craft == null || craft.ModuleInterface == null) return 0;

            WorldContainer interior = craft.ModuleInterface.GetInteriorWorld();
            if (interior == null) return 0;

            int n = 0;
            for (int i = 0; i < Components.MinionIdentities.Count; i++)
            {
                MinionIdentity id = Components.MinionIdentities[i];
                if (id == null) continue;
                if (id.GetMyWorldId() != interior.id) continue;

                n++;
                if (names != null) names.Add(id.GetProperName());
            }
            return n;
        }

        /// <summary>
        /// Tripulantes ARMAZENADOS nos modulos (sentados, em MinionStorage).
        /// ATENCAO: DestroyCraftAndModules chama DeleteStoredMinion neles, que e morte
        /// definitiva (OnHardDelete). Se este numero for maior que zero e nao houver
        /// capsula correspondente, existe uma lacuna a tratar.
        /// </summary>
        internal static int CountStored(Clustercraft craft, List<string> names)
        {
            if (craft == null || craft.ModuleInterface == null) return 0;

            int n = 0;
            foreach (Ref<RocketModuleCluster> module in craft.ModuleInterface.ClusterModules)
            {
                RocketModuleCluster mod = module.Get();
                if (mod == null) continue;

                MinionStorage store = mod.GetComponent<MinionStorage>();
                if (store == null) continue;

                List<MinionStorage.Info> list = store.GetStoredMinionInfo();
                if (list == null) continue;

                for (int i = 0; i < list.Count; i++)
                {
                    n++;
                    if (names != null) names.Add(list[i].name + " (armazenado)");
                }
            }
            return n;
        }
    }

    [HarmonyPatch(typeof(TemporalTear), nameof(TemporalTear.ConsumeCraft))]
    internal static class TemporalTear_ConsumeCraft_NoKill_Patch
    {
        private static bool Prefix(TemporalTear __instance, Clustercraft craft)
        {
            // Config desligada: vanilla age normalmente (mata todos os do interior).
            if (!TemporalTearNoKillDuplicant.Enabled) return true;

            if (__instance == null || craft == null) return true;

            // ---- Guards identicas ao vanilla, na mesma ordem --------------------
            if (!__instance.IsOpen()) return true;
            if (craft.Location != __instance.Location) return true;
            if (craft.IsFlightInProgress()) return true;
            if (!TemporalTear.HasDuplicantOnBoard(craft)) return true;

            // ---- Corpo do vanilla, MENOS o laco que mata ------------------------
            // Nota: DestroyCraftAndModules ainda apaga os ARMAZENADOS via
            // DeleteStoredMinion. So os do interior sao preservados por este patch.
            List<string> names = new List<string>();
            int walking = TemporalTearNoKillDuplicant.CountWalking(craft, names);
            int stored = TemporalTearNoKillDuplicant.CountStored(craft, names);

            UnityEngine.Debug.Log(StarMapExpandedMod.LOG_PREFIX
                + "[TEAR] resgate ativo no foguete '" + craft.Name + "'"
                + " | interior=" + walking
                + " | armazenados=" + stored
                + " (armazenados serao destruidos por DestroyCraftAndModules)");

            for (int i = 0; i < names.Count; i++)
            {
                UnityEngine.Debug.Log(StarMapExpandedMod.LOG_PREFIX
                    + "[TEAR]   tripulante: " + names[i]);
            }

            craft.DestroyCraftAndModules();
            TemporalTearNoKillDuplicant.MarkConsumed(__instance);

            UnityEngine.Debug.Log(StarMapExpandedMod.LOG_PREFIX
                + "[TEAR] " + walking + " tripulante(s) preservado(s) para as capsulas.");

            return false;
        }
    }
}