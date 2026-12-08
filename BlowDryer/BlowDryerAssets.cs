using System.IO;
using UnityEngine;

namespace BlowDryer
{
    public static class BlowDryerAssets
    {
        public static GameObject greatHairParticles;

        public static class Colors
        {
            public static Color fabulous = new Color32(255, 245, 86, 255);
        }

        public static void LateLoadAssets()
        {
            try
            {
                string assetsFolder = Path.Combine(FAssets.ModPath, "assets");
                string fullPath = Path.Combine(assetsFolder, "sparkles.png");

                Debug.Log("[BlowDryer] Procurando PNG em: " + fullPath);
                Debug.Log("[BlowDryer] Arquivo existe? " + File.Exists(fullPath));

                var texture = FAssets.LoadTexture("sparkles", assetsFolder);

                if (texture == null)
                {
                    Debug.LogWarning("[BlowDryer] FALHA: textura não carregou.");
                    return;
                }

                Debug.Log("[BlowDryer] Textura carregada: " + texture.width + "x" + texture.height);

                greatHairParticles = BuildSparklePrefab(texture);

                Debug.Log("[BlowDryer] Prefab criado: " + (greatHairParticles != null));
            }
            catch (System.Exception e)
            {
                Debug.LogWarning("[BlowDryer] EXCEÇÃO: " + e);
            }
        }

        public static GameObject GetParticles()
        {
            if (greatHairParticles == null)
                LateLoadAssets();
            return greatHairParticles;
        }

        private static GameObject BuildSparklePrefab(Texture2D texture)
        {
            var go = new GameObject("BlowDryerSparkles");
            go.SetLayerRecursively(Game.PickupableLayer);

            var ps = go.AddComponent<ParticleSystem>();
            var renderer = go.GetComponent<ParticleSystemRenderer>();

            var shader = Shader.Find("Klei/BloomedParticleShader");
            Debug.Log("[BlowDryer] Shader encontrado? " + (shader != null));

            var material = new Material(shader != null ? shader : Shader.Find("Sprites/Default"));
            material.SetTexture("_MainTex", texture);
            material.SetColor("_TintColor", Colors.fabulous);
            material.renderQueue = RenderQueues.Liquid;

            renderer.material = material;
            renderer.renderMode = ParticleSystemRenderMode.Billboard;
            renderer.lengthScale = 2;
            renderer.enabled = true;
            renderer.sortingOrder = 0;

            var main = ps.main;
            main.duration = 5f;
            main.loop = true;
            main.startLifetime = 0.5f;
            main.startSpeed = 5f;
            main.startSize = 1f;
            main.startColor = Color.white;
            main.maxParticles = 5;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.playOnAwake = true;


            var emission = ps.emission;
            emission.rateOverTime = 10f;

            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Cone;
            shape.radius = 0.2f;
            shape.angle = 25f;

            // ===== SPRITE SHEET: 4 frames de 50x50 =====
            var sheet = ps.textureSheetAnimation;
            sheet.enabled = true;
            sheet.numTilesX = 4;          // 200 / 50 = 4 colunas
            sheet.numTilesY = 1;          // 50 / 50 = 1 linha
            sheet.animation = ParticleSystemAnimationType.WholeSheet;
            sheet.frameOverTime = new ParticleSystem.MinMaxCurve(1f, 0f);
            sheet.startFrame = new ParticleSystem.MinMaxCurve(0f, 3f); // frame aleatório 0..3
            sheet.cycleCount = 1;
            sheet.timeMode = ParticleSystemAnimationTimeMode.Lifetime;

            var sizeOverLifetime = ps.sizeOverLifetime;
            sizeOverLifetime.enabled = true;
            sizeOverLifetime.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0f, 1f, 1f, 0f));

            var colorOverLifetime = ps.colorOverLifetime;
            colorOverLifetime.enabled = true;
            var gradient = new Gradient();
            gradient.SetKeys(
                new GradientColorKey[]
                {
            new GradientColorKey(Color.white, 0f),
            new GradientColorKey(Color.white, 1f)
                },
                new GradientAlphaKey[]
                {
            new GradientAlphaKey(1f, 0f),
            new GradientAlphaKey(1f, 0.7f),
            new GradientAlphaKey(0f, 1f)
                }
            );
            colorOverLifetime.color = new ParticleSystem.MinMaxGradient(gradient);

            ps.Play();

            return go;
        }
    }
}