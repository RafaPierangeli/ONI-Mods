using System;
using KSerialization;
using UnityEngine;

namespace StarMapExpanded
{

    internal static class SunGeo
    {
        /// <summary>Anéis 0 e 1 ficam vazios: é o buraco em volta do sol.</summary>
        internal const int InnerRing = 2;

        /// <summary>Onde o start world precisa cair, para sair de cima do sol.</summary>
        internal const int StartRing = 3;
    }
    /// <summary>
    /// Explosões solares: de tempos em tempos o sol brilha mais, e quem está mais perto
    /// recebe mais luz. Só multiplica o valor em runtime — nunca escreve no mundo nem no
    /// fixed trait, para não conflitar com o "Asteroid Sky" que o jogador escolheu no CGM.
    ///
    /// Espelha o mecanismo do SkyEvents (GravitasToolkit): patch postfix em
    /// TimeOfDay.UpdateSunlightIntensity, multiplicando world.currentSunlightIntensity.
    /// Esse campo é RECALCULADO a cada chamada a partir de world.sunlight, então o
    /// fator não acumula entre frames.
    /// </summary>
    internal static class SunFlare
    {
        /// <summary>Duração de uma explosão, em ciclos.</summary>
        internal const float Duration = 0.2f;

        /// <summary>Amplitude no hex do sol: 1.0 dobra o lux. Cai a zero na borda do mapa.</summary>
        internal const float Amplitude = 1.0f;

        /// <summary>Intervalo entre explosões, em ciclos (sorteado nesta faixa).</summary>
        internal const float MinGap = 0.1f;
        internal const float MaxGap = 2f;

        private static Notification notice;

        /// <summary>Fator do mundo agora. 1 = sem explosão.</summary>
        internal static float Boost(int worldId)
        {
            SunFlareState state = SunFlareState.Instance;
            if (state == null || !state.Active) return 1f;
            return 1f + Amplitude * Proximity(worldId);
        }

        internal static bool IsFlaring
        {
            get
            {
                SunFlareState state = SunFlareState.Instance;
                return state != null && state.Active;
            }
        }

        /// <summary>
        /// 1 no hex do sol, 0 na borda. Usa a posição REAL do sol: ele pode estar em
        /// qualquer célula, porque o jogador move no editor do CGM.
        /// </summary>
        private static float Proximity(int worldId)
        {
            ClusterGrid grid = ClusterGrid.Instance;
            SunEntity sun = SunEntity.Instance;
            if (grid == null || sun == null) return 0f;

            WorldContainer world = ClusterManager.Instance != null
                ? ClusterManager.Instance.GetWorld(worldId)
                : null;
            if (world == null || world.IsModuleInterior) return 0f;

            ClusterGridEntity entity = world.GetComponent<ClusterGridEntity>();
            if (entity == null) return 0f;

            int rings = grid.numRings;
            if (rings <= 2) return 0f;

            float d = AxialUtil.GetDistance(sun.Location, entity.Location);
            float rim = rings - 1 - SunGeo.InnerRing;   // primeiro anel com planeta
            if (rim <= 0f) return 0f;

            return Mathf.Clamp01(1f - (d - SunGeo.InnerRing) / rim);
        }

        /// <summary>Uma vez por segundo: abre e fecha as janelas de explosão.</summary>
        internal static void Tick()
        {
            SunFlareState state = SunFlareState.Instance;
            if (state == null || GameClock.Instance == null) return;

                        if (!ModSettings.Current.EnableSolarFlares || !SunFeature.Enabled || !SunEntity.Present)
            {
                state.Clear();
                DropNotice();
                return;
            }

            float now = GameClock.Instance.GetTimeInCycles();

            if (state.NextAt < 0f)
            {
                state.Schedule(now);
                return;
            }

            if (state.Active && now >= state.Until)
            {
                state.Close(now);
                SunEntity.RefreshVisual();
                return;
            }

            if (!state.Active && now >= state.NextAt)
            {
                state.Open(now);
                SunEntity.RefreshVisual();
                Notify();
                Debug.Log("[StarMapExpanded] [FLARE] explosão solar até " + state.Until.ToString("0.00") + " ciclos");
            }
        }

        private static void Notify()
        {
            if (NotificationManager.Instance == null) return;
            DropNotice();

            notice = new Notification(
                MODSTRINGS.UI.STARMAPEXPANDED.NOTIFY.FLARES_TITLE,
                NotificationType.Neutral,
                (list, d) => MODSTRINGS.UI.STARMAPEXPANDED.NOTIFY.FLARES_TOOLTIP,
                expires: false);

            NotificationManager.Instance.AddNotification(notice);
        }

        private static void DropNotice()
        {
            if (notice != null && NotificationManager.Instance != null)
                NotificationManager.Instance.RemoveNotification(notice);
            notice = null;
        }

        /// <summary>Estado de um save, no SaveGame. Nada do jogo vanilla é tocado.</summary>
        [SerializationConfig(MemberSerialization.OptIn)]
        public sealed class SunFlareState : KMonoBehaviour, ISim1000ms
        {
            [Serialize] public float NextAt = -1f;
            [Serialize] public float Until = -1f;

            internal static SunFlareState Instance { get; private set; }

            public bool Active => Until > 0f;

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

            public void Sim1000ms(float dt) {
            SunFlare.Tick();
            }

            internal void Schedule(float now)
            {
                NextAt = now + UnityEngine.Random.Range(MinGap, MaxGap);
            }

            internal void Open(float now)
            {
                Until = now + Duration;
            }

            internal void Close(float now)
            {
                Until = -1f;
                Schedule(now);
            }

            internal void Clear()
            {
                Until = -1f;
                NextAt = -1f;
            }
        }
    }
}