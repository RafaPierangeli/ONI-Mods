// 

using Klei.AI;
using UnityEngine;

namespace BlowDryer
{
    public class GreatHairSparkle : KMonoBehaviour, ISim1000ms
    {
        private static readonly Vector3 OFFSET = new Vector3(0f, 1f, 0.1f);

        private GameObject sparkleFX;
        private Klei.AI.Effects effects;
        private bool active;

        protected override void OnSpawn()
        {
            base.OnSpawn();
            effects = GetComponent<Klei.AI.Effects>();
            if (effects != null && effects.HasEffect(Effects.GreatHairId))
                BeginSparkle();
        }

        public void BeginSparkle()
        {
            var prefab = BlowDryerAssets.GetParticles();
            if (prefab == null)
            {
                Debug.LogWarning("[BlowDryer] Prefab indisponível.");
                return;
            }

            if (sparkleFX == null)
            {
                sparkleFX = Object.Instantiate(prefab);
                sparkleFX.transform.position = transform.GetPosition() + OFFSET;
                sparkleFX.transform.SetParent(transform);
                sparkleFX.SetActive(true);
            }

            if (!active)
            {
                active = true;
                SimAndRenderScheduler.instance.Add(this, false);
            }
        }

        public void StopSparkle()
        {
            active = false;

            if (sparkleFX != null)
            {
                Object.Destroy(sparkleFX);
                sparkleFX = null;
            }

            SimAndRenderScheduler.instance.Remove(this);
        }

        public void Sim1000ms(float dt)
        {
            if (!active) return;

            // lê o tempo restante direto do efeito — sem timer paralelo
            if (effects == null || !effects.HasEffect(Effects.GreatHairId))
            {
                StopSparkle();
                return;
            }

            var instance = effects.Get(Effects.GreatHairId);
            if (instance == null || instance.timeRemaining <= 0f)
            {
                StopSparkle();
            }
        }

        protected override void OnCleanUp()
        {
            StopSparkle();
            base.OnCleanUp();
        }
    }
}