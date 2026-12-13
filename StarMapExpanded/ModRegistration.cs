using System;
using System.Collections.Generic;
using HarmonyLib;
using STRINGS;

namespace StarMapExpanded
{
    /// <summary>
    /// Registro do Módulo de Ancoragem Orbital.
    ///
    /// ONDE O MÓDULO APARECE — fonte: RocketryUtils do mod Rocketry Expanded
    /// (Sgt_Imalas), que é a referência pública para isso:
    ///
    ///     SelectModuleSideScreen.moduleButtonSortOrder.Insert(index, moduleId);
    ///
    /// É essa List<string> estática que monta os botões da tela de seleção de módulos do
    /// foguete. NÃO é o TUNING.BUILDINGS.PLANORDER e NÃO é ModUtil.AddBuildingToPlanScreen:
    /// a entrada "Rocketry" do PLANORDER contém estruturas (LaunchPad, Gantry, engines,
    /// tanks, cargo) e colocar o módulo lá o faria aparecer no menu de construção da colônia.
    ///
    /// O Sgt usa um sistema próprio de RocketCategory porque ele REESCREVE a tela. A lista
    /// vanilla é plana; para nós, inserir já entrega o resultado.
    ///
    /// REGISTRO DO TIPO: GeneratedBuildings.LoadGeneratedBuildings(List<Type> types)
    /// instancia cada IBuildingConfig da lista e chama BuildingConfigManager.RegisterBuilding
    /// dentro de try/catch com log de exceção — caminho canônico, ordem do jogo, erro legível.
    /// </summary>
    [HarmonyPatch(typeof(GeneratedBuildings), nameof(GeneratedBuildings.LoadGeneratedBuildings))]
    internal static class GeneratedBuildings_OrbitAnchor_Register
    {
        private static void Prefix(List<Type> types)
        {
            if (types == null) return;

            if (!types.Contains(typeof(OrbitAnchorModuleConfig)))
                types.Add(typeof(OrbitAnchorModuleConfig));

            Strings.Add("STRINGS.BUILDINGS.PREFABS.STARMAPEXPANDEDORBITANCHOR.NAME",
                        "Orbit Anchor Module");
            Strings.Add("STRINGS.BUILDINGS.PREFABS.STARMAPEXPANDEDORBITANCHOR.EFFECT",
                        "Keeps the rocket stationary while it drills or harvests.");
            Strings.Add("STRINGS.BUILDINGS.PREFABS.STARMAPEXPANDEDORBITANCHOR.DESC",
                        "A clamp that locks the rocket to one hex while work is in progress.");
        }

        // private static void Postfix()
        // {
        //     RocketModuleRegistration.InsertIntoModuleScreen(
        //         OrbitAnchorModuleConfig.ID, "ResearchModule");
        // }

        private static void Postfix()
        {
            RocketModuleRegistration.Register(OrbitAnchorModuleConfig.ID, "ResearchModule");
        }
    }

    [HarmonyPatch(typeof(Db), nameof(Db.Initialize))]
		public static class Db_Initialize_Patch
		{
			private static void Postfix()
			{
                BuildingUtils.AddBuildingToTech(OrbitAnchorModuleConfig.ID, "Jetpacks");
			}
		}

    public static class BuildingUtils
	{
		public static void AddBuildingToTech(string buildingID, string techID)
		{
			Tech tech = Db.Get().Techs.Get(techID);
			bool flag = tech != null;
			if (flag)
			{
				tech.unlockedItemIDs.Add(buildingID);
			}
			else
			{
				Debug.LogWarning("AddBuildingToTech() Failed to Find tech ID: " + techID);
			}
		}
	}

    // internal static class RocketModuleRegistration
    // {
    //     /// <summary>
    //     /// Insere o módulo na lista de botões da tela de seleção de módulos do foguete.
    //     ///
    //     /// Try/catch deliberado: SelectModuleSideScreen é do assembly do jogo e não veio no
    //     /// decompilado que eu li — a referência é o RocketryUtils do Sgt. Se a Klei renomear
    //     /// a classe numa atualização, isto vira uma linha de erro explícita no Player.log em
    //     /// vez de uma exceção que impede o mod de carregar.
    //     /// </summary>
    //     internal static void InsertIntoModuleScreen(string moduleId, string afterId)
    //     {
    //         try
    //         {
    //             List<string> order = SelectModuleSideScreen.moduleButtonSortOrder;
    //             if (order == null) return;

    //             if (order.Contains(moduleId)) return;

    //             int index = order.IndexOf(afterId);
    //             if (index < 0) order.Add(moduleId);
    //             else order.Insert(index + 1, moduleId);

    //             UnityEngine.Debug.Log(StarMapExpandedMod.LOG_PREFIX
    //                 + "[MODULE] registrado na tela de modulos apos '" + afterId
    //                 + "' (indice " + order.IndexOf(moduleId) + " de " + order.Count + ")");
    //         }
    //         catch (Exception e)
    //         {
    //             UnityEngine.Debug.LogWarning(StarMapExpandedMod.LOG_PREFIX
    //                 + "[MODULE] SelectModuleSideScreen.moduleButtonSortOrder indisponivel: "
    //                 + e.Message + " — o modulo nao aparece na tela de selecao.");
    //         }
    //     }
    // }
}