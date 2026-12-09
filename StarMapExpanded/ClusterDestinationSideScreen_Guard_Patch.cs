using System.Reflection;
using HarmonyLib;

namespace StarMapExpanded
{
    /// <summary>
    /// Impede o NRE do ClusterDestinationSideScreen quando o alvo em memória foi destruído.
    ///
    /// POR QUE ISSO ACONTECE — e não é bug nosso:
    ///
    ///   1. SetTarget(target) faz "this.targetSelector = target.GetComponent<...>()" e NÃO
    ///      cancela as inscrições anteriores. Os handles m_refreshHandle /
    ///      m_refreshOnCancelHandle continuam pertencendo ao selector ANTIGO.
    ///   2. OnShow(true) faz "this.m_refreshHandle = this.targetSelector.Subscribe(...)",
    ///      sobrescrevendo o handle antigo SEM Unsubscribe. A inscrição anterior fica órfã.
    ///   3. OnShow(false) chama Unsubscribe no targetSelector ATUAL, que já não é o dono
    ///      daquele handle. Também não cancela nada.
    ///
    /// Resultado: cada troca de seleção com o painel aberto deixa uma lambda viva. Quando
    /// qualquer coisa chama SetDestination num daqueles objetos, a lambda roda Refresh(null),
    /// que executa:
    ///
    ///     if (!this.targetSelector.IsAtDestination())   // sem null-check
    ///
    /// Se o alvo atual já foi destruído, IsAtDestination() chama Component.ThrowDestroyed()
    /// e a exceção sobe pela pilha inteira — inclusive para dentro do nosso SetDestination.
    ///
    /// POR QUE PATCHAR Refresh E NÃO O NOSSO CÓDIGO: conserta a causa para todos os
    /// chamadores. Nós somos apenas o gatilho mais frequente, porque giramos foguetes a cada
    /// N segundos. Um foguete vanilla lançando, um pacote, um meteoro ou a própria UI também
    /// acordariam a mesma lambda órfã.
    ///
    /// Skipar o Refresh é seguro: se o alvo morreu, não há o que desenhar. O painel é
    /// reconstruído no próximo SetTarget.
    /// </summary>
    [HarmonyPatch(typeof(ClusterDestinationSideScreen), "Refresh")]
    internal static class ClusterDestinationSideScreen_Refresh_Guard
    {
        private static readonly PropertyInfo TargetSelector =
            AccessTools.Property(typeof(ClusterDestinationSideScreen), "targetSelector");

        public static bool Prepare()
        {
            if (TargetSelector == null)
            {
                UnityEngine.Debug.LogWarning(StarMapExpandedMod.LOG_PREFIX
                    + "guarda do ClusterDestinationSideScreen desativada: campo targetSelector mudou.");
                return false;
            }
            return true;
        }

        public static bool Prefix(ClusterDestinationSideScreen __instance)
        {
            try
            {
                ClusterDestinationSelector sel =
                    TargetSelector.GetValue(__instance, null) as ClusterDestinationSelector;

                if (sel.IsNullOrDestroyed())
                {
                    if (OrbitMotor.Diagnostics)
                    {
                        UnityEngine.Debug.Log(StarMapExpandedMod.LOG_PREFIX
                            + "[UI] Refresh ignorado: alvo do painel de destino foi destruído.");
                    }
                    return false;   // pula o vanilla
                }
            }
            catch
            {
                return false;       // qualquer falha aqui é do painel, não do jogo
            }
            return true;
        }
    }
}