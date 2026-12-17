namespace StarMapExpanded
{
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