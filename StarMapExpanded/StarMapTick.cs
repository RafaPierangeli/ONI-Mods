using System;
using UnityEngine;

namespace StarMapExpanded
{
    /// <summary>
    /// Host de tick do mod. Objeto criado em runtime, nao serializado:
    /// remover o mod nao deixa residuo no save.
    ///
    /// Gate pelo GameClock: Update roda todo frame, mas so processa quando o
    /// segundo de jogo muda. Pausado, o relogio nao anda e nada acontece.
    /// </summary>
    internal sealed class StarMapTick : MonoBehaviour
    {
        private static bool installed;

        private int lastSecond = -1;

        public static void Install()
        {
            if (installed) return;
            installed = true;

            GameObject go = new GameObject("StarMapExpanded.Tick");
            UnityEngine.Object.DontDestroyOnLoad(go);
            go.AddComponent<StarMapTick>();

            if (OrbitMotor.Diagnostics)
            {
                UnityEngine.Debug.Log(StarMapExpandedMod.LOG_PREFIX + "tick host instalado.");
            }
        }

        private void Update()
        {
            try
            {
                GameClock clock = GameClock.Instance;
                if (clock == null) return;

                int second = Mathf.FloorToInt(clock.GetTime());
                if (second == lastSecond) return;
                lastSecond = second;

                PlanetMover.Tick();
            }
            catch (Exception e)
            {
                UnityEngine.Debug.LogError(StarMapExpandedMod.LOG_PREFIX + "erro no tick: " + e);
            }
        }
    }
}