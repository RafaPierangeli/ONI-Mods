using System;
using System.Collections;
using UnityEngine;

namespace StarMapExpanded
{
    /// <summary>
    /// Visual da queda e do flash. Adaptado de ChibakuTensei.FallingVisual / ImpactVisual.
    ///
    /// USA O SHADER E OS SPRITES DO DLC4 — os mesmos do Demolior vanilla. Se qualquer um
    /// faltar (jogo sem DLC4), Descend lança e a cratera inteira é abortada antes de mexer
    /// no mundo. Isso é de propósito: melhor não destruir nada do que destruir sem visual.
    /// </summary>
    internal static class MiniImpactVisuals
    {
        private const string ShaderName = "Klei/DLC4/LargeImpactorCometShader";

        public static IEnumerator Descend(MiniBlastPlan plan, float seconds)
        {
            WorldContainer world = ClusterManager.Instance.GetWorld(plan.WorldId);
            if (world == null) throw new InvalidOperationException("mundo da queda sumiu");

            Shader shader = Shader.Find(ShaderName);
            Sprite comet = Assets.GetSprite("Demolior_final_broken");
            Sprite explosion = Assets.GetSprite("contact_explode_fx_animationSheet");

            if (shader == null || comet == null || explosion == null ||
                CameraController.Instance == null)
            {
                throw new InvalidOperationException("recursos visuais do DLC4 indisponiveis");
            }

            Material mat = new Material(shader);
            CameraController camera = CameraController.Instance;

            Vector3 end = Grid.CellToPos(Grid.XYToCell(plan.Centre.x, plan.Centre.y));
            Vector3 start = end;
            start.y = world.WorldOffset.y + world.WorldSize.y + plan.Radius * 2;

            Vector3 position = start;

            Vector4[] explosions = new Vector4[30];
            for (int i = 0; i < explosions.Length; i++)
                explosions[i] = new Vector4(0f, 0f, -10000f, 0f);

            mat.SetTexture("_CometTex", comet.texture);
            mat.SetTexture("_ExplosionTex", explosion.texture);
            mat.SetFloat("_CometWidth", plan.Radius * 2f);
            mat.SetFloat("_CometRatio", (float)comet.texture.height / comet.texture.width);
            mat.SetFloat("_LandingProgress", 0f);
            mat.SetVectorArray("_ExplosionLocations", explosions);

            Func<RenderTexture, Material> draw = delegate(RenderTexture src)
            {
                mat.SetVector("_CometWorldPosition",
                    new Vector4(position.x, position.y, 0f, 0f));
                return mat;
            };

            bool registered = false;

            try
            {
                camera.RegisterCustomScreenPostProcessingEffect(draw);
                registered = true;

                float elapsed = 0f;
                while (elapsed < seconds)
                {
                    if (ClusterManager.Instance == null ||
                        ClusterManager.Instance.GetWorld(plan.WorldId) == null)
                    {
                        throw new InvalidOperationException("mundo sumiu durante a queda");
                    }

                    // Pausa do jogo não avança a queda — mesmo critério do referência.
                    if (SpeedControlScreen.Instance == null || !SpeedControlScreen.Instance.IsPaused)
                        elapsed += Time.deltaTime;

                    position = Vector3.Lerp(start, end, Mathf.Clamp01(elapsed / seconds));
                    yield return null;
                }
            }
            finally
            {
                if (registered && camera != null)
                    camera.UnregisterCustomScreenPostProcessingEffect(draw);

                UnityEngine.Object.Destroy(mat);
            }
        }

        // ==================================================================

        /// <summary>Flash curto no ponto do impacto. Vive ~1,23 s, como o original.</summary>
        public static void Flash(Vector3 position, int worldId, float diameter)
        {
            Shader shader = Shader.Find(ShaderName);
            Sprite sprite = Assets.GetSprite("contact_explode_fx_animationSheet");

            if (shader == null || sprite == null)
            {
                Game.Instance.SpawnFX(SpawnFXHashes.MeteorImpactMetal, position, 0f);
                return;
            }

            GameObject go = new GameObject("StarMapExpanded_ImpactFlash");
            ImpactFlash flash = go.AddComponent<ImpactFlash>();
            flash.Init(worldId, position, diameter, shader, sprite);
        }
    }

    /// <summary>Componente do flash. Auto-destrói após 1,23 s ou se o mundo ativo mudar.</summary>
    internal sealed class ImpactFlash : MonoBehaviour
    {
        private Material material;
        private CameraController camera;
        private float began;
        private int world;
        private readonly Vector4[] explosions = new Vector4[30];

        internal void Init(int worldId, Vector3 position, float diameter, Shader shader, Sprite sprite)
        {
            world = worldId;
            began = Time.timeSinceLevelLoad;

            material = new Material(shader);
            material.SetTexture("_CometTex", Texture2D.blackTexture);
            material.SetTexture("_ExplosionTex", sprite.texture);
            material.SetVector("_CometWorldPosition", new Vector4(-100000f, -100000f, 0f, 0f));
            material.SetFloat("_LandingProgress", 1f);
            material.SetFloat("_CometWidth", 1f);
            material.SetFloat("_CometRatio", 1f);

            for (int i = 0; i < explosions.Length; i++)
                explosions[i] = new Vector4(0f, 0f, -10000f, 0f);

            explosions[0] = new Vector4(position.x, position.y, began, diameter);
            material.SetVectorArray("_ExplosionLocations", explosions);

            camera = CameraController.Instance;
            if (camera != null)
                camera.RegisterCustomScreenPostProcessingEffect(Draw);
        }

        private Material Draw(RenderTexture src)
        {
            material.SetFloat("_UnscaledTime", Time.unscaledTime);
            return material;
        }

        private void Update()
        {
            if (Time.timeSinceLevelLoad - began > 1.2333333f ||
                ClusterManager.Instance == null ||
                ClusterManager.Instance.activeWorldId != world)
            {
                UnityEngine.Object.Destroy(gameObject);
            }
        }

        private void OnDestroy()
        {
            if (camera != null)
                camera.UnregisterCustomScreenPostProcessingEffect(Draw);

            if (material != null)
                UnityEngine.Object.Destroy(material);
        }
    }
}