using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using TemplateClasses;
using UnityEngine;

namespace StarMapExpanded
{
    /// <summary>
    /// Cratera do mini-demolidor. Adaptado de ChibakuTensei.Explosion.
    ///
    /// POR QUE Execute E Run SÃO SEPARADOS:
    /// C# proíbe 'yield return' dentro de um try que tenha catch. Run contém o corpo real com
    /// try/finally (yield é legal em try-finally); Execute faz o laço manual de MoveNext dentro
    /// de um try/catch SEM yield — o 'yield return current' fica fora do try interno.
    ///
    /// NÃO usar 'using (IEnumerator ...)': o IEnumerator não-genérico não implementa
    /// IDisposable. O Dispose é feito à mão, com cast, no finally.
    ///
    /// LIMITE GEOMÉTRICO: centro sorteado só na METADE SUPERIOR do mundo, então a cratera
    /// nunca alcança o núcleo nem o magma. Mesmo critério do mod de referência.
    /// </summary>
    internal static class MiniDemoliorImpact
    {
        private const string TemplateId = "dlc4::poi/asteroid_impacts/potato_large";

        /// <summary>Temperatura do material gerado, em °C.</summary>
        //private const float ImpactTemperatureC = 500f;

        /// <summary>Duração da queda visual, em segundos. Pausa do jogo não conta.</summary>
        private const float DescentSeconds = 8f;

        public static bool InProgress { get; private set; }

        // ==================================================================
        // Entrada
        // ==================================================================

        /// <summary>
        /// Inicia a cratera. false = outra já está em andamento; o chamador deve manter o
        /// impactor vivo e tentar de novo no próximo segundo.
        /// </summary>
        internal static bool TryStart(int worldId, int radiusCells)
        {
            if (InProgress) return false;

            MiniBlastPlan plan;
            try
            {
                plan = Prepare(worldId, radiusCells);
            }
            catch (Exception e)
            {
                UnityEngine.Debug.LogWarning(StarMapExpandedMod.LOG_PREFIX
                    + "[MINI] cratera abortada: " + e.Message);
                return true;   // consumimos o evento: o impactor deve sumir
            }

            InProgress = true;

                        UnityEngine.Debug.Log(StarMapExpandedMod.LOG_PREFIX
                + "[MINI] cratera iniciada world=" + worldId
                + " centro=(" + plan.Centre.x + "," + plan.Centre.y + ")"
                + " raio=" + radiusCells
                + " temp=" + (plan.Cells.Count > 0 ? (plan.Cells[0].temperature - 273.15f).ToString("0") : "?") + "C"
                + " celulas=" + plan.Cells.Count);

            SaveGame.Instance.StartCoroutine(Execute(plan));
            return true;
        }

        /// <summary>Limpa o flag. Chamar no load do save, junto dos outros resets do mod.</summary>
        internal static void ResetState()
        {
            InProgress = false;
        }

        // ==================================================================
        // Wrapper: laço manual, yield fora do try/catch
        // ==================================================================

        private static IEnumerator Execute(MiniBlastPlan plan)
        {
            IEnumerator inner = Run(plan);

            try
            {
                while (true)
                {
                    object current = null;
                    bool moved;

                    try
                    {
                        moved = inner.MoveNext();
                        if (moved) current = inner.Current;
                    }
                    catch (Exception e)
                    {
                        UnityEngine.Debug.LogWarning(StarMapExpandedMod.LOG_PREFIX
                            + "[MINI] erro na cratera: " + e.Message);
                        break;
                    }

                    if (!moved) break;

                    yield return current;   // fora de qualquer try/catch
                }
            }
            finally
            {
                IDisposable disposable = inner as IDisposable;
                if (disposable != null) disposable.Dispose();

                InProgress = false;
            }
        }

        // ==================================================================
        // Corpo real: try/finally, yield permitido
        // ==================================================================

        private static IEnumerator Run(MiniBlastPlan plan)
        {
            GameObject cleanerGo = null;

            try
            {
                // 1) Queda visual (respeita pausa)
                IEnumerator descent = MiniImpactVisuals.Descend(plan, DescentSeconds);
                while (descent.MoveNext())
                    yield return descent.Current;

                // 2) Limpeza + som + flash
                cleanerGo = new GameObject("StarMapExpanded_ImpactCleaner");
                cleanerGo.SetActive(false);
                MiniBlastCleaner cleaner = cleanerGo.AddComponent<MiniBlastCleaner>();

                CellOffset[] area = plan.Cells
                    .Select(c => new CellOffset(c.location_x, c.location_y))
                    .ToArray();

                SaveGame.Instance.worldGenSpawner.ClearSpawnersInArea(
                    new Vector2(plan.Centre.x, plan.Centre.y), area);

                foreach (Cell c in plan.Cells)
                {
                    int cell = Grid.XYToCell(plan.Centre.x + c.location_x,
                                             plan.Centre.y + c.location_y);

                    if (!Grid.IsValidCellInWorld(cell, plan.WorldId))
                        throw new InvalidOperationException("mundo mudou durante o impacto");

                    cleaner.DestroyCell(cell);
                }

                if (ClusterManager.Instance.activeWorldId == plan.WorldId)
                {
                    Vector3 pos = Grid.CellToPos(Grid.XYToCell(plan.Centre.x, plan.Centre.y));
                    KFMOD.PlayOneShot(GlobalAssets.GetSound("Asteroid_explode", false), pos, 1f);
                    MiniImpactVisuals.Flash(pos, plan.WorldId, plan.Radius * 2f);
                }

                yield return null;

                // 3) Substituir células pelo material do template
                bool done = false;
                HandleVector<Game.CallbackInfo>.Handle handle =
                    Game.Instance.callbackManager.Add(
                        new Game.CallbackInfo(delegate { done = true; }, false));

                for (int i = 0; i < plan.Cells.Count; i++)
                {
                    Cell c = plan.Cells[i];
                    int cell = Grid.XYToCell(plan.Centre.x + c.location_x,
                                             plan.Centre.y + c.location_y);

                    if (!Grid.IsValidCellInWorld(cell, plan.WorldId))
                        throw new InvalidOperationException("mundo mudou durante a geracao");

                    SimMessages.SetBackwallData(cell,
                        ElementLoader.GetElementIndex(c.backwallElement),
                        c.backwallMass, c.backwallTemperature);

                    SimMessages.ReplaceElement(cell, c.element,
                        CellEventLogger.Instance.TemplateLoader,
                        c.mass, c.temperature, byte.MaxValue, 0,
                        i == plan.Cells.Count - 1 ? handle.index : -1);
                }

                float started = Time.realtimeSinceStartup;
                while (!done)
                {
                    if (Time.realtimeSinceStartup - started > 120f)
                        throw new TimeoutException("timeout ao gerar o material da cratera");

                    yield return null;
                }

                UnityEngine.Debug.Log(StarMapExpandedMod.LOG_PREFIX
                    + "[MINI] cratera concluida world=" + plan.WorldId);
            }
            finally
            {
                if (cleanerGo != null) Util.KDestroyGameObject(cleanerGo);
            }
        }

        // ==================================================================
        // Geometria
        // ==================================================================

        private static MiniBlastPlan Prepare(int worldId, int radiusCells)
        {
            WorldContainer world = ClusterManager.Instance.GetWorld(worldId);
            if (world == null || world.IsModuleInterior)
                throw new InvalidOperationException("mundo alvo invalido: " + worldId);

            Sprite sprite = Assets.GetSprite("Demolior_final_broken");
            if (sprite == null)
                throw new InvalidOperationException("sprite Demolior_final_broken ausente");

            // Extensão vertical do sprite: garante que a base do impactor caiba no mundo.
            int bottomExtent = Math.Max(radiusCells,
                Mathf.CeilToInt((float)radiusCells * sprite.texture.height /
                                sprite.texture.width));

            int worldH = world.WorldSize.y;
            int worldW = world.WorldSize.x;

            // Banda ideal do mod de referência: metade superior, nunca o núcleo.
            int minY = worldH / 2 + 20 + bottomExtent;
            int maxY = worldH - bottomExtent;

            // MUNDO BAIXO: a banda pode ficar vazia. Antes isso lançava exceção e o impacto
            // simplesmente não acontecia — a cratera no céu ou inexistente em mundos menores.
            // Agora degrada para a melhor banda possível em vez de abortar.
            if (minY >= maxY)
            {
                minY = Mathf.Max(radiusCells + 1, worldH / 2);
                maxY = Mathf.Max(minY + 1, worldH - Mathf.Max(radiusCells, worldH / 8));

                UnityEngine.Debug.LogWarning(StarMapExpandedMod.LOG_PREFIX
                    + "[MINI] mundo baixo (h=" + worldH + "); banda da cratera ajustada para "
                    + minY + ".." + maxY);
            }

            int minX = radiusCells;
            int maxX = worldW - radiusCells;

            if (minX >= maxX || minY >= maxY)
                throw new InvalidOperationException(
                    "mundo " + worldId + " nao comporta raio " + radiusCells
                    + " (w=" + worldW + " h=" + worldH + ")");

            int localX = UnityEngine.Random.Range(minX, maxX);
            int localY = UnityEngine.Random.Range(minY, maxY);

            TemplateContainer template = TemplateCache.GetTemplate(TemplateId);
            if (template == null || template.cells == null || template.cells.Count == 0)
                throw new InvalidOperationException("template " + TemplateId + " indisponivel");

            RectInt bounds = template.GetTemplateBounds(0);

            Dictionary<long, Cell> lookup = new Dictionary<long, Cell>(template.cells.Count);
            foreach (Cell c in template.cells)
                lookup[Key(c.location_x, c.location_y)] = c;

            MiniBlastPlan plan = new MiniBlastPlan
            {
                WorldId = world.id,
                Radius = radiusCells,
                Centre = new Vector2I(world.WorldOffset.x + localX,
                                      world.WorldOffset.y + localY)
            };

            float scale = (float)Math.Max(bounds.width, bounds.height) / (2f * radiusCells);
            float tempK = PickTemperatureK();

            for (int i = -radiusCells; i <= radiusCells; i++)
            {
                for (int j = -radiusCells; j <= radiusCells; j++)
                {
                    if (j * j + i * i > radiusCells * radiusCells) continue;

                    int gx = plan.Centre.x + j;
                    int gy = plan.Centre.y + i;

                    if (gx < world.WorldOffset.x || gy < world.WorldOffset.y) continue;
                    if (gx >= world.WorldOffset.x + world.WorldSize.x) continue;
                    if (gy >= world.WorldOffset.y + world.WorldSize.y) continue;

                    int cell = Grid.XYToCell(gx, gy);
                    if (!Grid.IsValidCellInWorld(cell, world.id)) continue;

                    SimHashes here = Grid.Element[cell].id;
                    if (here == SimHashes.Unobtanium || here == SimHashes.Void) continue;

                    Cell templateCell;
                    lookup.TryGetValue(
                        Key(Mathf.RoundToInt(bounds.center.x + j * scale),
                            Mathf.RoundToInt(bounds.center.y + i * scale)),
                        out templateCell);

                    if (templateCell != null &&
                        (templateCell.element == SimHashes.Unobtanium ||
                         templateCell.element == SimHashes.Void))
                    {
                        templateCell = null;
                    }

                    SimHashes element = WithoutMetal(
                        templateCell == null ? SimHashes.Vacuum : templateCell.element);

                    if (ElementLoader.FindElementByHash(element) == null)
                        throw new InvalidOperationException("elemento indisponivel: " + element);

                    plan.Cells.Add(new Cell(
                        j, i,
                        element, tempK,
                        templateCell == null ? 0f : templateCell.mass,
                        null, 0, false,
                        WithoutMetal(templateCell == null
                            ? SimHashes.Vacuum
                            : templateCell.backwallElement),
                        templateCell == null ? 0f : templateCell.backwallMass,
                        tempK));
                }
            }

            if (plan.Cells.Count == 0)
                throw new InvalidOperationException("nenhuma celula valida no raio");

            return plan;
        }
        private static float PickTemperatureK()
        {
            ModOptions cfg = ModSettings.Current;
            float min = cfg != null ? cfg.MiniDemoliorImpactTempMinC : 150f;
            float max = cfg != null ? cfg.MiniDemoliorImpactTempMaxC : 650f;

            if (max < min) max = min;

            return UnityEngine.Random.Range(min, max) + 273.15f;
        }

        /// <summary>
        /// Metal no template vira Granite: cratera não pode virar mina de minério.
        /// ATENÇÃO: a propriedade do jogo é 'Metalic', com UM L — é a grafia da Klei,
        /// não um erro de digitação. Não "corrigir" para Metallic.
        /// </summary>
        private static SimHashes WithoutMetal(SimHashes id)
        {
            Element e = ElementLoader.FindElementByHash(id);
            if (e != null &&
                (e.HasTag(GameTags.Metal) || e.HasTag(GameTags.RefinedMetal) ||
                 (e.substance != null && e.substance.Metalic)))
            {
                return SimHashes.Granite;
            }
            return id;
        }

        private static long Key(int x, int y)
        {
            return (long)x << 32 | (long)((ulong)y);
        }
    }

    // ======================================================================

    internal sealed class MiniBlastPlan
    {
        public int WorldId;
        public Vector2I Centre;
        public int Radius;
        public readonly List<Cell> Cells = new List<Cell>();
    }

    /// <summary>
    /// LargeComet com hooks vazios: dá DestroyCell sem disparar a lógica de cometa vanilla.
    /// </summary>
    internal sealed class MiniBlastCleaner : LargeComet
    {
        protected override void OnPrefabInit() { }
        protected override void OnSpawn() { }
        protected override void OnCleanUp() { }
    }

    /// <summary>
    /// Bloqueia o save enquanto a cratera é construída: alguns frames não sobrevivem a um
    /// Save chamado no meio de ReplaceElement.
    /// </summary>
    [HarmonyPatch(typeof(SaveLoader), "Save",
        new Type[] { typeof(string), typeof(bool), typeof(bool) })]
    internal static class SaveLoader_BlockDuringImpact
    {
        private static bool Prefix()
        {
            if (!MiniDemoliorImpact.InProgress) return true;

            UnityEngine.Debug.Log(StarMapExpandedMod.LOG_PREFIX
                + "[MINI] save adiado: cratera em andamento.");
            return false;
        }
    }
}