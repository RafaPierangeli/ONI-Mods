using System.Collections.Generic;
using KSerialization;
using UnityEngine;

namespace StarMapExpanded
{
    /// <summary>
    /// Os pares de buraco de minhoca de uma colônia, no SaveGame.
    ///
    /// Listas paralelas (o padrão do jogo): struct serializável em List é frágil.
    /// Só dados — os marcadores são recriados a cada load (D17).
    /// </summary>
    [SerializationConfig(MemberSerialization.OptIn)]
    internal sealed class WormholeData : KMonoBehaviour, ISim1000ms
    {
        internal static WormholeData Instance { get; private set; }

        [Serialize] internal bool placed;

        [Serialize] internal List<int> aR = new List<int>();
        [Serialize] internal List<int> aQ = new List<int>();
        [Serialize] internal List<int> bR = new List<int>();
        [Serialize] internal List<int> bQ = new List<int>();

        /// <summary>0 = claro (par 0), 1 = escuro (par 1).</summary>
        [Serialize] internal List<int> variant = new List<int>();

        /// <summary>Um foguete já atravessou.</summary>
        [Serialize] internal List<bool> known = new List<bool>();

        internal int Count => Mathf.Min(
            Mathf.Min(aR.Count, aQ.Count),
            Mathf.Min(Mathf.Min(bR.Count, bQ.Count), Mathf.Min(variant.Count, known.Count)));

        internal AxialI A(int i) => new AxialI(aR[i], aQ[i]);
        internal AxialI B(int i) => new AxialI(bR[i], bQ[i]);

        internal int IndexOfMouth(AxialI hex)
        {
            for (int i = 0; i < Count; i++)
                if (A(i) == hex || B(i) == hex) return i;
            return -1;
        }

        internal AxialI Twin(int i, AxialI from) => A(i) == from ? B(i) : A(i);

        internal int IndexOfVariant(int v)
        {
            for (int i = 0; i < Count; i++) if (variant[i] == v) return i;
            return -1;
        }

        internal int Add(int v, AxialI a, AxialI b)
        {
            aR.Add(a.r); aQ.Add(a.q);
            bR.Add(b.r); bQ.Add(b.q);
            variant.Add(v);
            known.Add(false);
            return Count - 1;
        }

        internal void RemoveAt(int i)
        {
            if (i < 0 || i >= Count) return;
            aR.RemoveAt(i); aQ.RemoveAt(i);
            bR.RemoveAt(i); bQ.RemoveAt(i);
            variant.RemoveAt(i); known.RemoveAt(i);
        }

        internal void ClearAll()
        {
            aR.Clear(); aQ.Clear();
            bR.Clear(); bQ.Clear();
            variant.Clear(); known.Clear();
            placed = false;
        }

        protected override void OnSpawn() { base.OnSpawn(); Instance = this; }

        protected override void OnCleanUp()
        {
            if (Instance == this) Instance = null;
            base.OnCleanUp();
        }

        public void Sim1000ms(float dt) {
            Wormholes.Tick(dt);
            }
    }
}