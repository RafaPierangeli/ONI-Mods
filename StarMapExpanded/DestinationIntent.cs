using System;
using System.Runtime.CompilerServices;
using HarmonyLib;
using UnityEngine;

namespace StarMapExpanded
{
    /// <summary>
    /// Registra o último destino escrito pela API (SetDestination) de cada seletor.
    ///
    /// SEPARA DUAS ESCRITAS QUE SÃO IDÊNTICAS QUANDO OLHADAS SÓ COMO AxialI:
    ///
    ///   1) SetDestination — jogador escolhendo no mapa, e nossas próprias correções
    ///      (RetargetWorldDestinations, SyncDockedCrafts). É escolha: NÃO mexer.
    ///
    ///   2) RocketClusterDestinationSelector.SetUpReturnTrip escreve this.m_destination
    ///      DIRETO, sem passar pela API (confirmado no decompilado). É resíduo do
    ///      Repeat: reparar.
    ///
    /// Sem isso, DestinationAnchor usa WorldOfRouteCell como oráculo — e WorldOfRouteCell
    /// responde "é rota deste planeta" para QUALQUER célula da rota, inclusive as que o
    /// planeta ainda não ocupou. O passo (4) então reescreve o destino para p.Location
    /// (o centro). Efeitos observados:
    ///   - a seleção parece cancelada;
    ///   - ao chegar, HasAsteroidDestination() é true e o foguete pousa;
    ///   - se o foguete já estava em órbita, ele deixa de orbitar (Location deixa de
    ///     ser igual ao destino) e voa ao centro para pousar.
    ///
    /// Sem state por save: ConditionalWeakTable morre junto com o seletor.
    /// </summary>
    internal static class DestinationIntent
    {
        private sealed class Entry
        {
            internal AxialI Value;
            internal bool Has;
        }

        private static readonly ConditionalWeakTable<ClusterDestinationSelector, Entry> Table =
            new ConditionalWeakTable<ClusterDestinationSelector, Entry>();

        internal static void Record(ClusterDestinationSelector sel, AxialI destination)
        {
            if (sel == null) return;

            try
            {
                Entry e = Table.GetOrCreateValue(sel);
                e.Value = destination;
                e.Has = true;
            }
            catch { }
        }

        /// <summary>O destino atual foi escrito pela API (e não pela escrita crua do Repeat)?</summary>
        internal static bool IsIntent(ClusterDestinationSelector sel, AxialI current)
        {
            if (sel == null) return false;

            try
            {
                Entry e;
                if (!Table.TryGetValue(sel, out e) || !e.Has) return false;
                return e.Value == current;
            }
            catch { return false; }
        }
    }

    // ----------------------------------------------------------------------

    /// <summary>
    /// Intercepta toda escrita de destino feita pelo foguete.
    ///
    /// O alvo é o tipo DERIVADO, não a base, para não registrar destinos de outros
    /// seletores do jogo (meteoros, sondas). SetDestination é override público — o
    /// nameof funciona, sem reflection.
    /// </summary>
    [HarmonyPatch(typeof(RocketClusterDestinationSelector),
                  nameof(RocketClusterDestinationSelector.SetDestination),
                  new[] { typeof(AxialI) })]
    internal static class RocketDestSelector_SetDestination_Intent_Patch
    {
        public static void Prefix(RocketClusterDestinationSelector __instance, AxialI location)
        {
            try { DestinationIntent.Record(__instance, location); }
            catch { }
        }
    }
}