using System.Reflection;
using HarmonyLib;

namespace StarMapExpanded
{
    internal static class NavigationEvents
    {
        private static readonly MethodInfo BaseArrival =
            AccessTools.Method(typeof(ClusterDestinationSelector), "OnClusterLocationChanged");

        public static bool FireArrival(ClusterDestinationSelector sel)
        {
            if (sel == null || BaseArrival == null) return false;

            ClusterGridEntity entity = sel.GetComponent<ClusterGridEntity>();
            if (entity == null) return false;

            AxialI loc = entity.Location;

            // Sem isso o base ignora o evento: ele só reage quando bate com m_destination.
            if (sel.GetDestination() != loc) return false;

            ClusterLocationChangedEvent evt = new ClusterLocationChangedEvent
            {
                entity = entity,
                oldLocation = loc,
                newLocation = loc
            };

            try
            {
                BaseArrival.Invoke(sel, new object[] { evt });
                return true;
            }
            catch (System.Exception ex)
            {
                UnityEngine.Debug.LogWarning(StarMapExpandedMod.LOG_PREFIX
                    + "[NAV] falha ao forçar chegada de '" + entity.Name + "': " + ex.Message);
                return false;
            }
        }
    }
}