using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using UnityEngine;

namespace StarMapExpanded
{
    /// <summary>
    /// Coloca o Módulo de Ancoragem na tela de seleção de módulos do foguete.
    ///
    /// DOIS CAMINHOS, PORQUE EXISTEM DUAS TELAS:
    ///
    ///   1) VANILLA — SelectModuleSideScreen.moduleButtonSortOrder é a List<string> estática
    ///      que monta os botões. Fonte: RocketryUtils.InsertRocketModuleToCategory, que faz
    ///      exatamente isso no final. É código do jogo, não do mod.
    ///
    ///   2) ROCKETRY EXPANDED (Sgt) — ele mantém Dictionary<int, List<string>> em PRegistry,
    ///      inicializado UMA vez com a chave CategoryInitKey, e monta os botões a partir
    ///      dessa lista categorizada. Inserir só na vanilla não basta: o módulo fica fora da
    ///      lista dele. A API pública dele é AddRocketModuleToBuildList(moduleId, RocketCategory).
    ///      Como é outro assembly, chamamos por reflexão.
    ///
    /// ORDEM: tenta o Sgt primeiro. O InsertRocketModuleToCategory dele JÁ faz a inserção
    /// vanilla também, então chamar os dois seria duplicação.
    /// </summary>
    internal static class RocketModuleRegistration
    {
        private const string SgtUtilsType = "UtilLibs.RocketryUtils";

        internal static void Register(string moduleId, string afterId)
        {
            LogState(moduleId, "ANTES");

            bool viaSgt = TryRegisterWithSgt(moduleId, afterId);

            if (!viaSgt)
                InsertVanilla(moduleId, afterId);

            LogState(moduleId, "DEPOIS");
        }

        // ==================================================================

        private static void InsertVanilla(string moduleId, string afterId)
        {
            try
            {
                List<string> order = SelectModuleSideScreen.moduleButtonSortOrder;
                if (order == null)
                {
                    Warn("moduleButtonSortOrder veio NULA.");
                    return;
                }

                if (order.Contains(moduleId))
                {
                    Log("ja estava na lista vanilla (indice " + order.IndexOf(moduleId) + ")");
                    return;
                }

                int index = order.IndexOf(afterId);
                if (index < 0) order.Add(moduleId);
                else order.Insert(index + 1, moduleId);

                Log("inserido na lista VANILLA apos '" + afterId + "' (indice "
                    + order.IndexOf(moduleId) + " de " + order.Count + ")");
            }
            catch (Exception e)
            {
                Warn("acesso a SelectModuleSideScreen.moduleButtonSortOrder falhou: " + e.Message);
            }
        }

        private static bool TryRegisterWithSgt(string moduleId, string afterId)
        {
            try
            {
                Type utils = AccessTools.TypeByName(SgtUtilsType);
                if (utils == null) return false;

                Type category = utils.GetNestedType("RocketCategory");
                if (category == null)
                {
                    Warn("RocketryUtils encontrado, mas RocketCategory nao. API mudou?");
                    return false;
                }

                object utility = Enum.Parse(category, "utility");

                // overload público: (string moduleId, RocketCategory category,
                //                    string placebehind = "", bool placebefore = false)
                MethodInfo m = utils.GetMethod(
                    "AddRocketModuleToBuildList",
                    new[] { typeof(string), category, typeof(string), typeof(bool) });

                if (m == null)
                {
                    // tenta o overload de array de categorias
                    Type arrayType = category.MakeArrayType();
                    m = utils.GetMethod(
                        "AddRocketModuleToBuildList",
                        new[] { typeof(string), arrayType, typeof(string), typeof(bool) });

                    if (m == null)
                    {
                        Warn("RocketryUtils encontrado, mas AddRocketModuleToBuildList nao. API mudou?");
                        return false;
                    }
                }

                object[] args = m.GetParameters()[1].ParameterType.IsArray
                    ? new object[] { moduleId, Array.CreateInstance(category, 0), afterId, false }
                    : new object[] { moduleId, utility, afterId, false };

                if (m.GetParameters()[1].ParameterType.IsArray)
                {
                    Array arr = (Array)args[1];
                    arr = Array.CreateInstance(category, 1);
                    arr.SetValue(utility, 0);
                    args[1] = arr;
                }

                m.Invoke(null, args);

                Log("registrado via SGT no grupo 'utility' (Rocketry Expanded ativo)");
                return true;
            }
            catch (Exception e)
            {
                Warn("tentativa via Sgt falhou: " + e.Message);
                return false;
            }
        }

        // ==================================================================

        /// <summary>
        /// Diagnóstico de boot. Responde as três perguntas que decidem o bug:
        ///   - o BuildingDef existe e tem AttachmentSlotTag = Rocket?
        ///   - o BuildingComplete tem RocketModule (o que a tela exige)?
        ///   - o id está na lista vanilla e na lista do Sgt?
        /// </summary>
        private static void LogState(string moduleId, string when)
        {
            BuildingDef def = Assets.GetBuildingDef(moduleId);

            string slot = "n/d";
            string rocketModule = "n/d";

            if (def != null)
            {
                slot = def.AttachmentSlotTag.Name ?? "(vazio)";

                if (def.BuildingComplete != null)
                {
                    bool hasCluster = def.BuildingComplete.GetComponent<RocketModuleCluster>() != null;
                    bool hasModule = def.BuildingComplete.GetComponent<RocketModule>() != null;
                    rocketModule = (hasCluster ? "Cluster" : "nao-cluster")
                                   + (hasModule ? " + RocketModule" : " SEM RocketModule");
                }
            }

            int vanillaCount = -1;
            bool vanillaHas = false;
            try
            {
                List<string> order = SelectModuleSideScreen.moduleButtonSortOrder;
                if (order != null)
                {
                    vanillaCount = order.Count;
                    vanillaHas = order.Contains(moduleId);
                }
            }
            catch { }

            bool sgtPresent = AccessTools.TypeByName(SgtUtilsType) != null;

            Log("[" + when + "] def=" + (def != null ? "OK" : "AUSENTE")
                + " | slot=" + slot
                + " | complete=" + rocketModule
                + " | showInMenu=" + (def != null ? def.ShowInBuildMenu.ToString() : "n/d")
                //+ " | tech=" + (def != null ? def.TechRequired : "n/d")
                + " | vanillaLista=" + vanillaCount + (vanillaHas ? " CONTEM" : " SEM")
                + " | sgt=" + (sgtPresent ? "PRESENTE" : "ausente"));
        }

        private static void Log(string msg)
        {
            UnityEngine.Debug.Log(StarMapExpandedMod.LOG_PREFIX + "[MODULE] " + msg);
        }

        private static void Warn(string msg)
        {
            UnityEngine.Debug.LogWarning(StarMapExpandedMod.LOG_PREFIX + "[MODULE] " + msg);
        }
    }
}