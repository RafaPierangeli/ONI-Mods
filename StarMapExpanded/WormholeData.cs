using System.Collections.Generic;
using KSerialization;
using UnityEngine;

namespace StarMapExpanded
{
    /// <summary>
    /// O único dado nosso que não é derivável das entidades: se um foguete já atravessou
    /// cada par. Todo o resto (posição, lado, variante, par) é tag de prefab ou índice
    /// vivo do ClusterGrid.
    ///
    /// Os campos do save antigo (aR/aQ/bR/bQ/variant/migrated/seeded) foram removidos
    /// depois da migração. O KSerialization ignora campo desconhecido na leitura, então
    /// abrir um save velho continua funcionando.
    /// </summary>
    [SerializationConfig(MemberSerialization.OptIn)]
    internal sealed class WormholeData : KMonoBehaviour
    {
        internal static WormholeData Instance { get; private set; }

        /// <summary>known[variant]: um foguete já atravessou aquele par.</summary>
        [Serialize] public List<bool> known = new List<bool>();

        internal bool Known(int v) => v >= 0 && v < known.Count && known[v];

        internal void SetKnown(int v)
        {
            while (known.Count <= v) known.Add(false);
            known[v] = true;
        }

        protected override void OnSpawn()
        {
            base.OnSpawn();
            Instance = this;
        }

        protected override void OnCleanUp()
        {
            if (Instance == this) Instance = null;
            base.OnCleanUp();
        }
    }
}