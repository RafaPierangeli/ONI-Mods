using HarmonyLib;
using System.Collections;
using System.Reflection;
using UnityEngine;

namespace StarMapExpanded
{
    internal static class ClusterFocus
{
    /// <summary>Unico lugar que desarma a rotina de foco do mapa estelar.</summary>
    private static readonly FieldInfo Moving =
        AccessTools.Field(typeof(ClusterMapScreen), "movingToTargetNISPosition");

    public static void Focus(ClusterGridEntity entity)
    {
        if (entity.IsNullOrDestroyed()) return;

        ManagementMenu menu = ManagementMenu.Instance;
        if (menu != null) menu.OpenClusterMap();

        ClusterMapScreen screen = ClusterMapScreen.Instance;
        if (screen == null || Moving == null) return;

        screen.SelectEntity(entity, false);
        screen.SetTargetFocusPosition(entity.Location, 0.0f);  // zoom nativo ate 150
        screen.StartCoroutine(Release(screen, 1.5f));
    }

    /// <summary>
    /// O vanilla so desarma o flag quando a camera chega a menos de 10u do alvo —
    /// e se o jogador arrastar, se a entidade sumir ou se SelectHex lancar antes,
    /// ele fica armado para sempre. Como OnShow(true) roda MoveToNISPosition a cada
    /// abertura, a camera volta ao alvo toda vez que o mapa abre. Aqui soltamos.
    /// </summary>
    private static IEnumerator Release(ClusterMapScreen screen, float seconds)
    {
        yield return new WaitForSecondsRealtime(seconds);
        if (screen != null) Moving.SetValue(screen, false);
    }
}
}