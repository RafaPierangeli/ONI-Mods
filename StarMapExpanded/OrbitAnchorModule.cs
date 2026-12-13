using System.Collections.Generic;
using UnityEngine;

namespace StarMapExpanded
{
    /// <summary>
    /// Marca o foguete para não orbitar enquanto minera/colhe.
    ///
    /// POR QUE O RESOLVE É PREGUIÇOSO (agora com prova):
    /// RocketModuleCluster.OnSpawn() só preenche CraftInterface depois de rodar, e os dois
    /// componentes vivem no mesmo GameObject — a ordem de OnSpawn é a ordem de adição dos
    /// componentes. Então OrbitAnchorModule.OnSpawn pode acontecer antes e ver null.
    /// Por isso: tenta no spawn, e tenta de novo em cada consulta até casar.
    ///
    /// CONFIRMADO: RocketModuleCluster.CraftInterface é propriedade pública (get/set),
    /// então não há reflexão aqui.
    /// </summary>
    internal sealed class OrbitAnchorModule : KMonoBehaviour
    {
        private static readonly List<OrbitAnchorModule> All = new List<OrbitAnchorModule>(4);

        private Clustercraft craft;

        protected override void OnSpawn()
        {
            if (!All.Contains(this)) All.Add(this);
            Resolve();
        }

        protected override void OnCleanUp()
        {
            All.Remove(this);
            craft = null;
        }

        private void Resolve()
        {
            if (craft != null && craft.gameObject != null) return;

            craft = null;

            RocketModuleCluster rmc = GetComponent<RocketModuleCluster>();
            if (rmc == null) return;

            CraftModuleInterface iface = rmc.CraftInterface;
            if (iface == null) return;

            craft = iface.GetComponent<Clustercraft>();
        }

        /// <summary>Este foguete tem o módulo? Poda entradas mortas no caminho.</summary>
        internal static bool AnyOn(Clustercraft c)
        {
            if (c == null || All.Count == 0) return false;

            for (int i = All.Count - 1; i >= 0; i--)
            {
                OrbitAnchorModule m = All[i];

                if (m == null) { All.RemoveAt(i); continue; }

                m.Resolve();

                if (m.craft == null) continue;
                if (m.craft == c) return true;
            }

            return false;
        }
    }
}