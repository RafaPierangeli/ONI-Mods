using System.Reflection;
using HarmonyLib;

namespace StarMapExpanded
{
    /// <summary>
    /// Apaga a linha do buraco quando o foco sai da boca.
    ///
    /// POR QUE SetSelectedEntity: é o único funil do mapa estelar — SelectEntity,
    /// SelectHex e OnSelectObject passam todos por ele, e é ele que fecha a sidescreen
    /// ao desselecionar. Um patch aqui cobre clicar noutro objeto, clicar num hex vazio,
    /// fechar a sidescreen e trocar de seleção, de uma vez.
    ///
    /// Sem isto a linha só morria em ClusterMapScreen.OnShow(false), isto é, fechando e
    /// reabrindo o mapa.
    ///
    /// O método é privado (private void SetSelectedEntity(ClusterGridEntity, bool)),
    /// por isso AccessTools + Prepare com verificação.
    /// </summary>
    [HarmonyPatch]
    internal static class ClusterMapScreen_SetSelectedEntity_ClearLine_Patch
    {
        private static MethodBase TargetMethod()
            => AccessTools.Method(typeof(ClusterMapScreen), "SetSelectedEntity",
                new[] { typeof(ClusterGridEntity), typeof(bool) });

        public static bool Prepare()
        {
            bool ok = TargetMethod() != null;
            if (!ok)
                UnityEngine.Debug.LogWarning("[StarMapExpanded] [WORMHOLE] SetSelectedEntity "
                    + "ausente; a linha só será limpa ao fechar o mapa.");
            return ok;
        }

        public static void Postfix(ClusterGridEntity entity)
        {
            // Continua sendo uma boca: outra linha será desenhada (DrawLine limpa antes).
            if (entity is WormholeMarker) return;

            Wormholes.ClearLine();
        }
    }
}