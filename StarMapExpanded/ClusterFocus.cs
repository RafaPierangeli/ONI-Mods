// using System.Reflection;
// using HarmonyLib;

// namespace StarMapExpanded
// {
//     /// <summary>
//     /// Leva a câmera até um foguete que está NO CLUSTER.
//     ///
//     /// O padrão do ViolentVolcano NÃO serve aqui: Grid.PosToCell, FocusCamera e
//     /// SetActiveWorld usam coordenadas de mundo, e um foguete em órbita não tem célula
//     /// de grid — ele vive numa célula do cluster.
//     ///
//     /// Chamadas verificadas em arquivos do jogo deste chat:
//     ///   ClusterMapScreen.Instance                                  (ClusterDestinationSideScreen)
//     ///   ClusterMapScreen.Instance.GetClusterMapHexAtLocation       (idem)
//     ///   ClusterMapScreen.Instance.OnHoverHex                       (idem)
//     ///
//     /// A abertura do mapa vai por reflexão porque eu NÃO vi ManagementMenu.cs. Se o método
//     /// existir, funciona; se não, loga uma linha e o foco só não centraliza — nunca quebra
//     /// o clique.
//     /// </summary>
//     internal static class ClusterFocus
//     {
//         private static readonly MethodInfo OpenMapMethod =
//             AccessTools.Method(typeof(ManagementMenu), "OpenClusterMap");

//         private static bool warnedMissingOpen;

//         public static void FocusCraft(Clustercraft craft)
//         {
//             if (craft.IsNullOrDestroyed()) return;

//             try
//             {
//                 OpenMap();

//                 ClusterMapScreen screen = ClusterMapScreen.Instance;
//                 if (screen == null) return;

//                 var hex = screen.GetClusterMapHexAtLocation(craft.Location);
//                 if (hex != null) screen.OnHoverHex(hex);
//             }
//             catch (System.Exception e)
//             {
//                 UnityEngine.Debug.LogWarning(StarMapExpandedMod.LOG_PREFIX
//                     + "[UI] falha ao focar foguete: " + e.Message);
//             }
//         }

//         private static void OpenMap()
//         {
//             ManagementMenu menu = ManagementMenu.Instance;
//             if (menu == null) return;

//             if (OpenMapMethod == null)
//             {
//                 if (!warnedMissingOpen)
//                 {
//                     warnedMissingOpen = true;
//                     UnityEngine.Debug.LogWarning(StarMapExpandedMod.LOG_PREFIX
//                         + "[UI] ManagementMenu.OpenClusterMap não existe; "
//                         + "o clique não abre o mapa estelar.");
//                 }
//                 return;
//             }

//             OpenMapMethod.Invoke(menu, null);
//         }
//     }
// }

namespace StarMapExpanded
{
    /// <summary>
    /// Leva a câmera até uma entidade que vive NO CLUSTER (foguete, planeta, POI).
    ///
    /// A sequência é a do MissionMonitor.FocusRocket, do mod Space Tracking And Tuning:
    ///   ManagementMenu.Instance.OpenClusterMap()
    ///   ClusterMapScreen.Instance.SelectEntity(entidade, true)
    ///   ClusterMapScreen.Instance.SetTargetFocusPosition(location, 0f)
    ///
    /// OnHoverHex NÃO seleciona — só move o hex sob o cursor. Era por isso que o clique
    /// abria o mapa sem marcar o foguete.
    ///
    /// NÃO se aplica aqui o padrão do ViolentVolcano: Grid.PosToCell, FocusCamera e
    /// SetActiveWorld trabalham em coordenadas de mundo, e nada no cluster tem célula
    /// de grid.
    /// </summary>
    internal static class ClusterFocus
    {
        public static void Focus(ClusterGridEntity entity)
        {
            if (entity.IsNullOrDestroyed()) return;

            try
            {
                ManagementMenu menu = ManagementMenu.Instance;
                if (menu != null) menu.OpenClusterMap();

                ClusterMapScreen screen = ClusterMapScreen.Instance;
                if (screen == null) return;

                screen.SelectEntity(entity, true);
                screen.SetTargetFocusPosition(entity.Location, 0f);
            }
            catch (System.Exception e)
            {
                UnityEngine.Debug.LogWarning(StarMapExpandedMod.LOG_PREFIX
                    + "[UI] falha ao focar entidade: " + e.Message);
            }
        }
    }
}