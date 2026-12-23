using System;
using UnityEngine;
using HarmonyLib;

namespace StarMapExpanded
{
    /// <summary>
    /// Garante que planetas VISÍVEIS tenham entrada no ClusterNameDisplayScreen.
    ///
    /// O BURACO DO VANILLA, provado nas duas classes do jogo:
    ///
    ///   ClusterNameDisplayScreen.LateUpdate DESTRÓI a entrada de todo planeta cujo
    ///   GetRevealLevel != Visible. Um planeta descoberto como "?" (Peeked) tem a
    ///   entrada criada e destruída no mesmo frame.
    ///
    ///   ClusterMapScreen.SetupVisGameObjects só chama AddNewEntry DENTRO do bloco
    ///   que exige !m_gridEntityVis.ContainsKey(entity). Quando o telescópio revela a
    ///   célula, o visualizador já existe (criado no estado Peeked), então o bloco é
    ///   pulado e AddNewEntry nunca roda de novo.
    ///
    /// Resultado: sprite visível, sem nome e sem a nossa linha de lux/rads (que é
    /// filha do rectTransform do nome). Só o reload conserta.
    ///
    /// AddNewEntry é idempotente (começa com "if (GetEntry != null) return;") e já
    /// chama UpdateName internamente quando cria — por isso NÃO precisamos patchear
    /// AddNewEntry nem reescrever o nome aqui.
    ///
    /// Chamar só com o mapa aberto: os eventos que chamam isto só existem nesse estado
    /// (o ClusterMapScreen assina OnFogOfWarRevealed e OnNewTelescopeTarget no OnShow).
    /// </summary>
    internal static class ClusterLabelEntries
    {
        internal static void Ensure()
        {
            try
            {
                ClusterNameDisplayScreen screen = ClusterNameDisplayScreen.Instance;
                if (screen == null) return;
                if (ClusterMapScreen.Instance == null) return;
                if (ClusterManager.Instance == null || ClusterGrid.Instance == null) return;

                foreach (WorldContainer world in ClusterManager.Instance.WorldContainers)
                {
                    if (world == null || world.IsModuleInterior) continue;

                    AsteroidGridEntity asteroid = world.GetComponent<AsteroidGridEntity>();
                    if (asteroid == null) continue;

                    // Só Visible: para Peeked o LateUpdate destruiria no frame seguinte.
                    if (ClusterMapScreen.GetRevealLevel(asteroid) != ClusterRevealLevel.Visible)
                        continue;

                    screen.AddNewEntry(asteroid);
                }
            }
            catch (Exception e)
            {
                Debug.LogWarning("[StarMapExpanded] [LABEL] Ensure: " + e.Message);
            }
        }
    }

    // ----------------------------------------------------------------------

    /// <summary>Fog revelado com o mapa aberto: é o evento que faltava.</summary>
    [HarmonyPatch(typeof(ClusterMapScreen), "OnFogOfWarRevealed", new[] { typeof(object) })]
    internal static class ClusterMapScreen_OnFogOfWarRevealed_Label_Patch
    {
        public static void Postfix()
        {
            ClusterLabelEntries.Ensure();
            SunLabel.RefreshAll();
        }
    }

    // ----------------------------------------------------------------------

    /// <summary>O telescópio passou a apontar para outro alvo.</summary>
    [HarmonyPatch(typeof(ClusterMapScreen), "OnNewTelescopeTarget", new[] { typeof(object) })]
    internal static class ClusterMapScreen_OnNewTelescopeTarget_Label_Patch
    {
        public static void Postfix()
        {
            ClusterLabelEntries.Ensure();
            SunLabel.RefreshAll();
        }
    }
}