using System.Reflection;
using System.Linq;
using HarmonyLib;
using System.Collections.Generic;
using System;
using UnityEngine;
using Klei.AI;

using System.Reflection.Emit;

namespace NewSkills
{
    public static class NeutroniumPatches
    {
        public const float DigTimeMultiplier = 5f;

        private static Material _digMat4;

        public const float DustYieldFraction = 0.0001f;

        private static Element Obsidian =>
            ElementLoader.FindElementByHash(SimHashes.Obsidian);

        private static Element Neutronium =>
            ElementLoader.FindElementByHash(SimHashes.Unobtanium);

        public static bool IsNeutronium(int cell)
        {
            return Grid.IsValidCell(cell)
                && Grid.Element[cell] != null
                && Grid.Element[cell].id == SimHashes.Unobtanium;
        }

        private static readonly System.Reflection.FieldInfo RequiredSkillPerkField =
    AccessTools.Field(typeof(Workable), "requiredSkillPerk");
        private static readonly System.Reflection.MethodInfo UpdateStatusItemMethod =
            AccessTools.Method(typeof(Workable), "UpdateStatusItem");

        public static Element FindNeutroniumDust(this IEnumerable<Element> elements)
        {
            return elements.FirstOrDefault((Element e) => e.id.ToString() == "UnobtaniumDust");
        }

        public static readonly Lazy<Element> NeutroniumDust = new Lazy<Element>(() =>
        {
            var result = ElementLoader.elements.FindNeutroniumDust();
            // Debug.Log(
            //   result != null
            //     ? "[DemolishNeutronium] Neutronium Dust element found, will be dropped by Neutronium digs."
            //     : "[DemolishNeutronium] Neutronium Dust not found, Neutronium digs will drop nothing."
            // );
            return result;
        });

        public static IEnumerable<CodeInstruction> NeutroniumToObsidian(
            this IEnumerable<CodeInstruction> instructions)
        {
            return instructions.Select(delegate (CodeInstruction instruction)
            {
                if (instruction.opcode == OpCodes.Ldc_I4)
                {
                    object operand = instruction.operand;
                    if (operand is int && (int)operand == 1838482828)
                    {
                        instruction.operand = 0;
                    }
                }
                return instruction;
            });
        }

        [HarmonyPatch(
          declaringType: typeof(BuildingDef),
          methodName: "IsAreaClear",
          argumentTypes: [
            typeof(GameObject), typeof(Int32), typeof(Orientation), typeof(ObjectLayer),
      typeof(ObjectLayer), typeof(Boolean), typeof(Boolean), typeof(String), typeof(Boolean)
          ],
          argumentVariations: [
            ArgumentType.Normal, ArgumentType.Normal, ArgumentType.Normal, ArgumentType.Normal,
      ArgumentType.Normal, ArgumentType.Normal, ArgumentType.Normal, ArgumentType.Out, ArgumentType.Normal
          ]
        )]
        public static class IsAreaClear
        {
            static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
            {
                //Log.Debug("Patching [BuildingDef.IsAreaClear] to treat neutronium like any other material...");
                return instructions.NeutroniumToObsidian();
            }
        }

        /// <summary>Prevents "Invalid build location" error when placing buildings on neutronium.</summary>
        [HarmonyPatch(declaringType: typeof(BuildingDef), methodName: "IsAreaValid")]
        public static class IsAreaValid
        {
            static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
            {
                //Log.Debug("Patching [BuildingDef.IsAreaValid] to treat neutronium like any other material...");
                return instructions.NeutroniumToObsidian();
            }
        }

        [HarmonyPatch(typeof(Diggable), "OnSolidChanged")]
        public static class Diggable_OnSolidChanged_StatusPatch
        {
            public static void Postfix(Diggable __instance)
            {
                if (!NeutroniumPatches.IsNeutronium(__instance.GetCell()))
                    return;

                // O ramo 255 do vanilla zera requiredSkillPerk — sem ele o Workable
                // nunca mostra o status "DigRequiresSkillPerk" (bandeira + capacete).
                RequiredSkillPerkField?.SetValue(__instance,
                    Db.Get().SkillPerks.CanDigUnobtanium.Id);

                // O UpdateStatusItem(null) vanilla já rodou DENTRO do original —
                // reexecutamos para a bandeira aparecer já no spawn do marcador.
                UpdateStatusItemMethod?.Invoke(__instance, new object[] { null });

                if (_digMat4 == null)
                {
                    Material base3 = __instance.materials[3]; // pá + 3 losângulos (tier ≥200)
                    _digMat4 = UnityEngine.Object.Instantiate(base3);
                    if (Assets.Sprites.TryGetValue(new HashedString("digIcon_4"),
                                            out Sprite s4))
                        _digMat4.mainTexture = s4.texture;
                    else
                    {
                        _digMat4 = __instance.materials[3]; // fallback: 3 losângulos
                    }
                }
                __instance.materialDisplay.sharedMaterial = _digMat4;
            }
        }

        // 1. Marcador válido: Undiggable() deixa de bloquear o neutrônio.
        //    Com isso o UpdateColor vanilla pinta valid/unreachable sozinho.
        [HarmonyPatch(typeof(Diggable), nameof(Diggable.Undiggable))]
        public static class Diggable_Undiggable_Patch
        {
            public static void Postfix(Element e, ref bool __result)
            {
                if (e.id == SimHashes.Unobtanium)
                    __result = false;
            }
        }

        // 2. Auto-cancel do Fast Friends: OnSpawn chama OnCancel() ANTES de
        //    criar o chore. Bloqueamos SOMENTE esse caso (chore == null);
        //    o cancel do jogador (chore != null) passa intacto.
        [HarmonyPatch(typeof(Diggable), "OnCancel")]
        public static class Diggable_OnCancel_Patch
        {
            public static bool Prefix(Diggable __instance)
            {
                return !(__instance.chore == null
                    && NeutroniumPatches.IsNeutronium(__instance.GetCell()));
            }
        }

        // 3. Tempo de escavação: vanilla devolve float.MaxValue para 255.
        //    Dança simétrica SEM estado: Prefix força obsidiana, Postfix
        //    multiplica e restaura. Ambos atuam só em neutrônio — mesmo com
        //    duas escavações simultâneas o elemento SEMPRE termina em 255.
        // [HarmonyPatch(typeof(Diggable), nameof(Diggable.GetApproximateDigTime),
        //     new[] { typeof(int) })]
        // public static class Diggable_GetApproximateDigTime_Patch
        // {
        //     public static void Prefix(int cell)
        //     {
        //         if (NeutroniumPatches.IsNeutronium(cell))
        //             Grid.Element[cell].hardness = NeutroniumPatches.Obsidian.hardness;
        //     }

        //     public static void Postfix(int cell, ref float __result)
        //     {
        //         if (!NeutroniumPatches.IsNeutronium(cell))
        //             return;
        //         __result *= NeutroniumPatches.DigTimeMultiplier;
        //         Grid.Element[cell].hardness = NeutroniumPatches.Neutronium.hardness;
        //     }
        // }

        [HarmonyPatch(typeof(Diggable), "GetApproximateDigTime",
    new[] { typeof(Diggable.DigTargetInfo) })]
public static class Diggable_GetApproximateDigTime_Patch
{
    // Troca a dureza só durante a chamada, para o vanilla calcular com a do obsidiana.
    public static void Prefix(Diggable.DigTargetInfo digTargetInfo)
    {
        Element e = digTargetInfo.element;
        if (e == null || e.id != SimHashes.Unobtanium)
            return;
        e.hardness = NeutroniumPatches.Obsidian.hardness;
    }

    // Multiplica o tempo e devolve a dureza original.
    public static void Postfix(Diggable.DigTargetInfo digTargetInfo, ref float __result)
    {
        Element e = digTargetInfo.element;
        if (e == null || e.id != SimHashes.Unobtanium)
            return;
        __result *= NeutroniumPatches.DigTimeMultiplier;
        e.hardness = NeutroniumPatches.Neutronium.hardness;
    }
}
        

        [HarmonyPatch(typeof(Diggable), "UpdateColor")]
        public static class Diggable_UpdateColor_Patch
        {
            private static readonly FieldInfo MultitoolContextField =
                AccessTools.Field(typeof(Diggable), "multitoolContext");

            public static void Postfix(Diggable __instance)
            {
                if (MultitoolContextField == null)
                    return;
                if (NeutroniumPatches.IsNeutronium(__instance.GetCell()))
                    MultitoolContextField.SetValue(__instance,
                        new HashedString("demolish"));
            }
        }


        // [HarmonyPatch(typeof(WorldDamage), nameof(WorldDamage.OnDigComplete))]
        // public static class WorldDamage_OnDigComplete_Patch
        // {
        //     private const float VanillaYieldFactor = 2f;

        //     public static void Prefix(int cell, ref float mass, ref UInt16 element_idx)
        //     {
        //         // 1) Neutrônio: troca para pó ou zera.
        //         if (ElementLoader.elements[element_idx].id == SimHashes.Unobtanium)
        //         {
        //             if (NeutroniumDust.Value is { } dust)
        //             {
        //                 element_idx = dust.idx;
        //                 mass *= NeutroniumPatches.DustYieldFraction; // 0,0001
        //             }
        //             else
        //             {
        //                 mass = 0f;
        //             }
        //         }

        //         // 2) Eficiência do duplicante, aplicada à massa que o vanilla vai usar.
        //         if (!DigContext.cellToWorker.TryGetValue(cell, out GameObject digger) || digger == null)
        //             return;

        //         float digging = digger.GetAttributes().Get(Db.Get().Attributes.Digging).GetTotalValue();
        //         int pct = DigEfficiency.TotalPct(digger, digging);
        //         mass *= (pct / 100f) * VanillaYieldFactor;
        //         DigEfficiencyPopup.Show(digger, pct);
        //     }
        // }

        // private static readonly HashSet<string> warnedDiggers = new HashSet<string>();

        // [HarmonyPatch(typeof(WorldDamage), nameof(WorldDamage.OnDigComplete))]
        // public static class WorldDamage_OnDigComplete_Patch
        // {
        //     private const float VanillaYieldFactor = 2f;

        //     public static void Prefix(int cell, ref float mass, ref UInt16 element_idx)
        //     {
        //         // ---------- 1) NEUTRÔNIO (independe de quem escavou) ----------
        //         Element el = null;
        //         if (element_idx < ElementLoader.elements.Count)
        //             el = ElementLoader.elements[element_idx];

        //         if (el != null && el.id == SimHashes.Unobtanium)
        //         {
        //             if (NeutroniumDust.Value is { } dust)
        //             {
        //                 element_idx = dust.idx;
        //                 mass *= NeutroniumPatches.DustYieldFraction;
        //             }
        //             else
        //             {
        //                 mass = 0f;
        //                 return;
        //             }
        //         }

        //         // ---------- 2) RENDIMENTO (só para quem tem skill de mineração) ----------
        //         if (!DigContext.cellToWorker.TryGetValue(cell, out GameObject digger)
        //             || digger == null)
        //             return;

        //         // Gate principal: MinionResume existe só em duplicantes.
        //         // Flydo, rovers e biobots usam StandardWorker e não têm.
        //         if (!IsSkillDigger(digger))
        //             return;

        //         // Atributos: biónico tem; se algum outro ator não tiver, ignora.
        //         var attributes = digger.GetAttributes();
        //         if (attributes == null)
        //         {
        //             WarnOnce(digger, "sem Attributes");
        //             return;
        //         }

        //         AttributeInstance diggingAttr = attributes.Get(Db.Get().Attributes.Digging);
        //         if (diggingAttr == null)
        //         {
        //             WarnOnce(digger, "sem atributo Digging");
        //             return;
        //         }

        //         float digging = diggingAttr.GetTotalValue();
        //         int pct = DigEfficiency.TotalPct(digger, digging);
        //         if (pct <= 0)
        //             return;

        //         mass *= (pct / 100f) * VanillaYieldFactor;
        //         DigEfficiencyPopup.Show(digger, pct);
        //     }

        //     private static bool IsSkillDigger(GameObject go)
        //     {
        //         // Duplicante comum e biónico: MinionResume presente.
        //         return go.GetComponent<MinionResume>() != null;
        //     }

        //     private static void WarnOnce(GameObject digger, string motivo)
        //     {
        //         // Uma linha por prefab, não por célula
        //         string chave = digger.PrefabID() + "|" + motivo;
        //         if (!warnedDiggers.Add(chave))
        //             return;
        //         Debug.Log("[NewSkills] Eficiência não aplicada (" + motivo + "): "
        //             + digger.PrefabID());
        //     }
        // }

        [HarmonyPatch(typeof(WorldDamage), nameof(WorldDamage.OnDigComplete))]
public static class WorldDamage_OnDigComplete_Patch
{
    private const float VanillaYieldFactor = 2f;

    public static void Prefix(int cell, ref float mass, ref UInt16 element_idx)
    {
        // 1) NEUTRÔNIO — idêntico ao original, não mexer.
        if (ElementLoader.elements[element_idx].id == SimHashes.Unobtanium)
        {
            if (NeutroniumDust.Value is { } dust)
            {
                element_idx = dust.idx;
                mass *= NeutroniumPatches.DustYieldFraction; // 0,0001
            }
            else
            {
                mass = 0f;
            }
        }

        // 2) RENDIMENTO — só para quem tem skill.
        if (!DigContext.cellToWorker.TryGetValue(cell, out GameObject digger) || digger == null)
            return;

        // Flydo, rover e biobot não têm MinionResume. Duplicante comum e biónico têm.
        if (digger.GetComponent<MinionResume>() == null)
            return;

        float digging = digger.GetAttributes().Get(Db.Get().Attributes.Digging).GetTotalValue();
        int pct = DigEfficiency.TotalPct(digger, digging);
        mass *= (pct / 100f) * VanillaYieldFactor;
        if(NewSkillsMod.Config.EnableMassPopUp)
        {
        DigEfficiencyPopup.Show(digger, pct);
        }
    }
}

        public static class DigContext
        {
            public static Dictionary<int, GameObject> cellToWorker = new Dictionary<int, GameObject>();
        }

        [HarmonyPatch(typeof(Workable), "StartWork")]
        public static class Workable_StartWork_Patch
        {
            public static bool Prefix(Workable __instance, WorkerBase worker_to_start)
            {
                if (__instance is Diggable)
                {
                    int num = Grid.PosToCell(__instance.transform.position);
                    DigContext.cellToWorker[num] = worker_to_start.gameObject;
                    //Debug.Log(string.Format("[OptimizedDigging] Dig started at cell {0} by {1}", num, worker_to_start.name));
                }
                return true;
            }
        }

        [HarmonyPatch(typeof(Workable), "StopWork")]
        public static class Workable_StopWork_Patch
        {
            public static void Prefix(Workable __instance, WorkerBase workerToStop, bool aborted)
            {
                if (__instance is Diggable)
                {
                    int num = Grid.PosToCell(__instance.transform.position);
                    GameObject x;
                    if (DigContext.cellToWorker.TryGetValue(num, out x) && x == workerToStop.gameObject)
                    {
                        DigContext.cellToWorker.Remove(num);
                        //global::Debug.Log(string.Format("[OptimizedDigging] Digging stopped at cell {0} by {1} → entry removed.", num, workerToStop.name));
                    }
                }
            }
        }

        [HarmonyPatch(typeof(Klei.AI.Attribute), "GetTooltip")]
        public static class Attribute_GetTooltip_DigEfficiency_Patch
        {
            public static void Postfix(AttributeInstance instance, ref string __result)
            {
                if (instance == null || instance.gameObject == null)
                    return;
                if (instance.Id != Db.Get().Attributes.Digging.Id)
                    return;

                GameObject dup = instance.gameObject;
                float digging = instance.GetTotalValue();
                int excavation = DigEfficiency.ExcavationPct(digging);
                int perks = DigEfficiency.PerkPct(dup);
                int total = DigEfficiency.TotalPct(dup, digging);

                __result += "\n\n" + string.Format(
                    ModStrings.DUPLICANTS.ATTRIBUTES.DIGGING_EFFICIENCY.LINE_TOTAL, total) +
                    "\n  " + string.Format(
                    ModStrings.DUPLICANTS.ATTRIBUTES.DIGGING_EFFICIENCY.LINE_BASE, DigEfficiency.BaseYieldPct) +
                    "\n  " + string.Format(
                    ModStrings.DUPLICANTS.ATTRIBUTES.DIGGING_EFFICIENCY.LINE_ATTRIBUTE, excavation, DigEfficiency.MaxExcavationPct) +
                    "\n  " + string.Format(
                    ModStrings.DUPLICANTS.ATTRIBUTES.DIGGING_EFFICIENCY.LINE_PERKS, perks);
            }
        }
    }
}