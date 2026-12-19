using HarmonyLib;
using System.Collections;
using System.Reflection;
using UnityEngine;

namespace StarMapExpanded
{
    internal static class ClusterFocus
{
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

    private static IEnumerator Release(ClusterMapScreen screen, float seconds)
    {
        yield return new WaitForSecondsRealtime(seconds);
        if (screen != null) Moving.SetValue(screen, false);
    }
}
}