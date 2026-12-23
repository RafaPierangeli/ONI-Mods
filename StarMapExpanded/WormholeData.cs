using System.Collections.Generic;
using KSerialization;
using UnityEngine;

namespace StarMapExpanded
{
    /// <summary>
    /// Os pares de buraco de minhoca de uma colônia, no SaveGame.
    ///
    /// Campos PUBLIC com [Serialize]: é o padrão vanilla (WorldContainer) e o único
    /// que serializa sem dúvida. Com 'internal' o reload devolvia listas vazias.
    ///
    /// Não usar 'placed' como fonte de verdade: derivar de Count. Um 'placed'
    /// salvo sozinho, com as listas vazias, bloqueava a auto-cura para sempre.
    /// </summary>
    [SerializationConfig(MemberSerialization.OptIn)]
    internal sealed class WormholeData : KMonoBehaviour, ISim1000ms
    {
        internal static WormholeData Instance { get; private set; }

        [Serialize] public List<int> aR = new List<int>();
        [Serialize] public List<int> aQ = new List<int>();
        [Serialize] public List<int> bR = new List<int>();
        [Serialize] public List<int> bQ = new List<int>();

        /// <summary>0 = claro (par 0), 1 = escuro (par 1).</summary>
        [Serialize] public List<int> variant = new List<int>();

        /// <summary>Um foguete já atravessou.</summary>
        [Serialize] public List<bool> known = new List<bool>();

        internal int Count
        {
            get
            {
                int n = aR.Count;
                if (aQ.Count < n) n = aQ.Count;
                if (bR.Count < n) n = bR.Count;
                if (bQ.Count < n) n = bQ.Count;
                if (variant.Count < n) n = variant.Count;
                if (known.Count < n) n = known.Count;
                return n;
            }
        }

        internal AxialI A(int i) => new AxialI(aR[i], aQ[i]);
        internal AxialI B(int i) => new AxialI(bR[i], bQ[i]);

        internal void Bind() => Instance = this;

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
        }

        /// <summary>
        /// Auto-cura de reconstrução: se os marcadores sumiram (ordem de load),
        /// são recriados no próximo segundo. Barato: uma comparação por segundo.
        /// </summary>
        public void Sim1000ms(float dt) => Wormholes.EnsureBuilt();

        protected override void OnSpawn()
        {
            base.OnSpawn();
            Instance = this;

            Debug.Log("[StarMapExpanded] [WORMHOLE] data onspawn: count=" + Count
                + " a=" + aR.Count + " b=" + bR.Count
                + " variant=" + variant.Count + " known=" + known.Count);
        }

        protected override void OnCleanUp()
        {
            if (Instance == this) Instance = null;
            base.OnCleanUp();
        }
    }
}