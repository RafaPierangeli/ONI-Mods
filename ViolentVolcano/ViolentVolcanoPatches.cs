// using System;
// using System.Collections.Generic;
// using System.Reflection;
// using System.Reflection.Emit;
// using HarmonyLib;
// using UnityEngine;

// namespace ViolentVolcano
// {
// 	public class ViolentVolcanoesPatches
// 	{
// 		[HarmonyPatch(typeof(Geyser.States))]
// 		[HarmonyPatch("InitializeStates")]
// 		public class GeyserStates_InitializeStates_Patch
// 		{
// 			private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions, ILGenerator il)
// 			{
// 				List<CodeInstruction> list = new List<CodeInstruction>(instructions);
// 				int num = -1;
// 				Label item = il.DefineLabel();
// 				for (int i = 1; i < list.Count; i++)
// 				{
// 					if (list[i].opcode == OpCodes.Callvirt && list[i - 1].opcode == OpCodes.Ldfld)
// 					{
// 						FieldInfo fieldInfo = list[i - 1].operand as FieldInfo;
// 						if (fieldInfo != null && fieldInfo == AccessTools.Field(typeof(Geyser.States.EruptState), "erupt"))
// 						{
// 							num = i;
// 							list[i].labels.Add(item);
// 							break;
// 						}
// 					}
// 				}
// 				List<CodeInstruction> collection = new List<CodeInstruction>
// 				{
// 					new CodeInstruction(OpCodes.Ret, null)
// 				};
// 				if (num != -1)
// 				{
// 					list.InsertRange(num, collection);
// 				}
// 				return list;
// 			}

// 			private static void Postfix(Geyser.States __instance)
// 			{
// 				FieldInfo emitterField = typeof(Geyser).GetField("emitter", BindingFlags.Instance | BindingFlags.NonPublic);
// 				__instance.erupt.TriggerOnEnter(GameHashes.GeyserEruption, (Geyser.StatesInstance smi) => true).TriggerOnExit(GameHashes.GeyserEruption, (Geyser.StatesInstance smi) => false).DefaultState(__instance.erupt.erupting).ScheduleGoTo((Geyser.StatesInstance smi) => smi.master.RemainingEruptTime(), __instance.post_erupt).Enter(delegate(Geyser.StatesInstance smi)
// 				{
// 					((ElementEmitter)emitterField.GetValue(smi.master)).SetEmitting(true);
// 				}).Update(delegate(Geyser.StatesInstance smi, float dt)
// 				{
// 					if ((smi.master.configuration.typeId == "small_volcano" || (smi.master.configuration.typeId == "big_volcano" && !smi.GetComponent<ElementEmitter>().isEmitterBlocked)) && !((ElementEmitter)emitterField.GetValue(smi.master)).isEmitterBlocked)
// 					{
// 						ViolentVolcanoesPatches.GeyserStates_InitializeStates_Patch.Burst(smi);
// 					}
// 				}, UpdateRate.SIM_1000ms, false).Exit(delegate(Geyser.StatesInstance smi)
// 				{
// 					((ElementEmitter)emitterField.GetValue(smi.master)).SetEmitting(false);
// 				});
// 				__instance.erupt.erupting.EventTransition(GameHashes.EmitterBlocked, __instance.erupt.overpressure, (Geyser.StatesInstance smi) => smi.GetComponent<ElementEmitter>().isEmitterBlocked).PlayAnim("erupt", KAnim.PlayMode.Loop);
// 				__instance.erupt.overpressure.EventTransition(GameHashes.EmitterUnblocked, __instance.erupt.erupting, (Geyser.StatesInstance smi) => !smi.GetComponent<ElementEmitter>().isEmitterBlocked).ToggleMainStatusItem(Db.Get().MiscStatusItems.SpoutOverPressure, null).PlayAnim("inactive", KAnim.PlayMode.Loop);
// 				__instance.post_erupt.PlayAnim("shake", KAnim.PlayMode.Loop).ToggleMainStatusItem(Db.Get().MiscStatusItems.SpoutIdle, null).ScheduleGoTo((Geyser.StatesInstance smi) => smi.master.RemainingEruptPostTime(), __instance.idle);
// 			}

// 			private static void Burst(Geyser.StatesInstance smi)
// 			{
// 				float temperature = smi.master.configuration.GetTemperature();
// 				float emitRate = smi.master.configuration.GetEmitRate();
// 				for (int i = 0; i < 3; i++)
// 				{
// 					GameObject gameObject = Util.KInstantiate(Assets.GetPrefab(MagmaCometConfig.ID), smi.master.transform.position + Vector3.up * 4f, Quaternion.identity, null, null, true, 0);
// 					gameObject.SetActive(true);
// 					Comet component = gameObject.GetComponent<Comet>();
// 					component.massRange = new Vector2(emitRate * 0.2f, emitRate * 0.3f);
// 					component.temperatureRange = new Vector2(temperature - 20f, temperature + 20f);
// 					component.ignoreObstacleForDamage.Set(smi.master.gameObject.GetComponent<KPrefabID>());
// 					if (!ViolentVolcanoMod.Config.CreateNaturalTiles)
// 					{
// 						component.addTiles = 0;
// 					}
// 					component.gameObject.AddOrGet<PrimaryElement>().Temperature = temperature;
// 					float num = UnityEngine.Random.Range(30f + (float)i * 40f - (float)i * 10f, 30f + (float)(i + 1) * 40f + (float)(3 - i) * 10f);
// 					float f = num * 0.017453292f;
// 					float num2 = 0f - Mathf.Cos(f) * 6f;
// 					if (num2 < 0f)
// 					{
// 						num2 = Math.Max(-5f, Math.Min(-1.5f, num2));
// 					}
// 					else
// 					{
// 						num2 = Math.Max(5f, Math.Max(1.5f, num2));
// 					}
// 					component.Velocity = new Vector2(num2, Mathf.Sin(f) * 10f);
// 					component.GetComponent<KBatchedAnimController>().Rotation = -num - 90f;
// 				}
// 			}

// 			private const float DEG2RAD = 0.017453292f;

// 			private const int TEMPERATURE_RANGE = 20;

// 			private const int COMET_COUNT = 3;
// 		}

// 		[HarmonyPatch("Sim33ms")]
// 		[HarmonyPatch(typeof(Comet))]
// 		public class Comet_Sim33ms_Patch
// 		{
// 			private static void Postfix(Comet __instance, float dt)
// 			{
// 				if (__instance.EXHAUST_ELEMENT == SimHashes.Magma)
// 				{
// 					__instance.Velocity = new Vector2(__instance.Velocity.x, __instance.Velocity.y - 16f * dt);
// 					__instance.GetComponent<KBatchedAnimController>().Rotation = -Vector2.SignedAngle(__instance.Velocity, Vector2.down);
// 				}
// 			}

// 			private const float gravity = 16f;
// 		}
// 	}
// }

//v2 - U60 - works 50/50

// using System.Runtime.CompilerServices;
// using HarmonyLib;
// using UnityEngine;

// namespace ViolentVolcano
// {
//     public static class VolcanoRuntime
//     {
//         public  const int   COMET_COUNT        = 3;
//         public  const float GRAVITY            = 16f;
//         public  const float VIOLENT_CHANCE     = 0.5f;
//         private const float DEG2RAD            = 0.017453292f;
//         private const float TEMPERATURE_JITTER = 20f;
//         private const float SPAWN_HEIGHT       = 4f;

//         private sealed class EruptionRoll { public bool violent; }

//         private static readonly ConditionalWeakTable<Geyser, EruptionRoll> rolls =
//             new ConditionalWeakTable<Geyser, EruptionRoll>();

//         public static bool IsCandidate(Geyser geyser)
//         {
//             if (geyser == null) return false;
//             var cfg = geyser.configuration;
//             if (cfg == null) return false;
//             return cfg.typeId == "small_volcano" || cfg.typeId == "big_volcano";
//         }

//         /// Sorteia uma vez por erupção. Sem entrada = ainda não sorteado.
//         public static bool IsViolent(Geyser geyser)
//         {
//             if (!IsCandidate(geyser)) return false;
//             if (rolls.TryGetValue(geyser, out EruptionRoll r)) return r.violent;

//             r = new EruptionRoll { violent = UnityEngine.Random.value < VIOLENT_CHANCE };
//             rolls.Add(geyser, r);
//             return r.violent;
//         }

//         public static void ClearRoll(Geyser geyser)
//         {
//             if (geyser != null) rolls.Remove(geyser);
//         }

//         public static void Burst(Geyser.StatesInstance smi)
//         {
//             Geyser master = smi.master;
//             float temperature = master.configuration.GetTemperature();
//             float emitRate    = master.configuration.GetEmitRate();

//             for (int i = 0; i < COMET_COUNT; i++)
//             {
//                 GameObject go = Util.KInstantiate(
//                     Assets.GetPrefab(MagmaCometConfig.ID),
//                     master.transform.GetPosition() + Vector3.up * SPAWN_HEIGHT,
//                     Quaternion.identity, null, null, true, 0);

//                 if (go == null) continue;

//                 // ⚠️ ANTES do SetActive: OnSpawn lê massRange / temperatureRange
//                 Comet comet = go.GetComponent<Comet>();
//                 comet.massRange        = new Vector2(emitRate * 0.2f, emitRate * 0.3f);
//                 comet.temperatureRange = new Vector2(temperature - TEMPERATURE_JITTER,
//                                                      temperature + TEMPERATURE_JITTER);
//                 comet.ignoreObstacleForDamage.Set(master.GetComponent<KPrefabID>());
//                 if (!ViolentVolcanoMod.Config.CreateNaturalTiles)
//                     comet.addTiles = 0;

//                 go.SetActive(true);   // aqui RandomizeMassAndTemperature roda com os valores certos

//                 // ângulo, velocidade e rotação (assimetria preservada do original)
//                 float deg = UnityEngine.Random.Range(
//                     30f + i * 40f - i * 10f,
//                     30f + (i + 1) * 40f + (3 - i) * 10f);

//                 float rad = deg * DEG2RAD;
//                 float vx  = -Mathf.Cos(rad) * 6f;
//                 vx = vx < 0f ? Mathf.Max(-5f, Mathf.Min(-1.5f, vx))
//                              : Mathf.Max(5f,  vx);

//                 comet.Velocity = new Vector2(vx, Mathf.Sin(rad) * 10f);
//                 go.GetComponent<KBatchedAnimController>().Rotation = -deg - 90f;
//             }
//         }
//     }

//     [HarmonyPatch(typeof(Geyser.States), nameof(Geyser.States.InitializeStates))]
//     public static class GeyserStates_InitializeStates_Patch
//     {
//         public static void Postfix(Geyser.States __instance)
//         {
//             // só adiciona. Nada de vanilla é removido ou re-registrado.
//             __instance.erupt.erupting
//                 .Update((smi, dt) =>
//                 {
//                     if (VolcanoRuntime.IsViolent(smi.master))
//                         VolcanoRuntime.Burst(smi);
//                 }, UpdateRate.SIM_1000ms, false);

//             __instance.erupt.Exit(smi => VolcanoRuntime.ClearRoll(smi.master));
//         }
//     }

//     [HarmonyPatch(typeof(Comet), nameof(Comet.Sim33ms))]
//     public static class Comet_Sim33ms_Patch
//     {
//         private static void Prefix(Comet __instance, float dt)
//         {
//             if (__instance.EXHAUST_ELEMENT != SimHashes.Magma) return;

//             Vector2 v = __instance.Velocity;
//             v.y -= VolcanoRuntime.GRAVITY * dt;
//             __instance.Velocity = v;

//             __instance.GetComponent<KBatchedAnimController>().Rotation =
//                 -Vector2.SignedAngle(v, Vector2.down);
//         }
//     }

// }

//v3 - works chance de erepçao, amssa de magma
// using System.Runtime.CompilerServices;
// using HarmonyLib;
// using UnityEngine;

// namespace ViolentVolcano
// {
//     public static class VolcanoRuntime
//     {
//         public  const int   COMET_COUNT        = 3;
//         public  const float GRAVITY            = 16f;
//         private const float DEG2RAD            = 0.017453292f;
//         private const float TEMPERATURE_JITTER = 20f;
//         private const float SPAWN_HEIGHT       = 4f;
//         private const string MOD_ORIGIN_ID     = "ViolentVolcano";

//         private sealed class EruptionRoll
//         {
//             public bool violent;
//             public bool hasModification;
//             public Geyser.GeyserModification modification;
//         }

//         private static readonly ConditionalWeakTable<Geyser, EruptionRoll> rolls =
//             new ConditionalWeakTable<Geyser, EruptionRoll>();

//         private static GameObject cometPrefab;

//         public static ModOptions Cfg
//         {
//             get
//             {
//                 if (ViolentVolcanoMod.Config == null)
//                     ViolentVolcanoMod.Config = new ModOptions();
//                 return ViolentVolcanoMod.Config;
//             }
//         }

//         public static bool IsCandidate(Geyser geyser)
//         {
//             if (geyser == null || geyser.configuration == null) return false;
//             return geyser.configuration.typeId == "small_volcano"
//                 || geyser.configuration.typeId == "big_volcano";
//         }

//         // ---------- ciclo da erupção ----------

//         public static void OnEruptionStart(Geyser geyser)
//         {
//             if (!IsCandidate(geyser)) return;

//             rolls.Remove(geyser);

//             EruptionRoll roll = new EruptionRoll();
//             float chance = Mathf.Clamp((float)Cfg.ViolentChance, 0f, 100f);
//             roll.violent = UnityEngine.Random.value * 100f < chance;

//             if (roll.violent)
//                 ApplyMagmaBoost(geyser, roll);

//             rolls.Add(geyser, roll);
//         }

//         public static void OnEruptionEnd(Geyser geyser)
//         {
//             if (geyser == null) return;

//             if (rolls.TryGetValue(geyser, out EruptionRoll roll) && roll.hasModification)
//                 RemoveOurModifications(geyser);

//             rolls.Remove(geyser);
//         }

//         public static bool IsViolent(Geyser geyser)
//         {
//             if (geyser == null) return false;
//             return rolls.TryGetValue(geyser, out EruptionRoll r) && r.violent;
//         }

//         // ---------- magma extra ----------

//         private static void ApplyMagmaBoost(Geyser geyser, EruptionRoll roll)
//         {
//             float pct = Mathf.Clamp((float)Cfg.MassBonusPercent, 0f, 500f);
//             if (pct <= 0f) return;

//             roll.modification = new Geyser.GeyserModification
//             {
//                 originID = MOD_ORIGIN_ID,
//                 massPerCycleModifier = pct / 100f
//             };

//             geyser.AddModification(roll.modification);
//             roll.hasModification = true;
//         }

//         private static void RemoveOurModifications(Geyser geyser)
//         {
//             if (geyser.modifications == null) return;

//             for (int i = geyser.modifications.Count - 1; i >= 0; i--)
//             {
//                 Geyser.GeyserModification m = geyser.modifications[i];
//                 if (m.originID == MOD_ORIGIN_ID)
//                     geyser.RemoveModification(m);
//             }
//         }

//         // ---------- cometas ----------

//         private static GameObject GetCometPrefab()
//         {
//             if (cometPrefab != null) return cometPrefab;

//             cometPrefab = Assets.GetPrefab(MagmaCometConfig.ID);
//             if (cometPrefab == null)
//             {
//                 Debug.LogError("[ViolentVolcano] Assets.GetPrefab('" + MagmaCometConfig.ID +
//                                "') = null. Verifique IEntityConfig/GetDlcIds() no MagmaCometConfig.");
//             }
//             return cometPrefab;
//         }

//         public static void Burst(Geyser.StatesInstance smi)
//         {
//             Geyser master = smi.master;
//             if (master == null || master.configuration == null) return;

//             GameObject prefab = GetCometPrefab();
//             if (prefab == null) return;

//             float temperature = master.configuration.GetTemperature();
//             float emitRate    = master.configuration.GetEmitRate();
//             Vector3 origin    = master.transform.GetPosition() + Vector3.up * SPAWN_HEIGHT;
//             bool  createTiles = Cfg.CreateNaturalTiles;

//             for (int i = 0; i < COMET_COUNT; i++)
//             {
//                 GameObject go = Util.KInstantiate(prefab, origin, Quaternion.identity,
//                                                   null, null, true, 0);
//                 if (go == null) continue;

//                 Comet comet = go.GetComponent<Comet>();
//                 if (comet == null) { Util.KDestroyGameObject(go); continue; }

//                 // ⚠️ ANTES do SetActive: OnSpawn lê massRange / temperatureRange
//                 comet.massRange        = new Vector2(emitRate * 0.2f, emitRate * 0.3f);
//                 comet.temperatureRange = new Vector2(temperature - TEMPERATURE_JITTER,
//                                                      temperature + TEMPERATURE_JITTER);
//                 comet.ignoreObstacleForDamage.Set(master.GetComponent<KPrefabID>());
//                 if (!createTiles)
//                     comet.addTiles = 0;

//                 go.SetActive(true);

//                 // ângulo, velocidade e rotação (assimetria preservada do original)
//                 float deg = UnityEngine.Random.Range(
//                     30f + i * 40f - i * 10f,
//                     30f + (i + 1) * 40f + (3 - i) * 10f);

//                 float rad = deg * DEG2RAD;
//                 float vx  = -Mathf.Cos(rad) * 6f;
//                 vx = vx < 0f ? Mathf.Max(-5f, Mathf.Min(-1.5f, vx))
//                              : Mathf.Max(5f,  vx);

//                 comet.Velocity = new Vector2(vx, Mathf.Sin(rad) * 10f);

//                 KBatchedAnimController anim = go.GetComponent<KBatchedAnimController>();
//                 if (anim != null) anim.Rotation = -deg - 90f;
//             }
//         }
//     }

//     [HarmonyPatch(typeof(Geyser.States), nameof(Geyser.States.InitializeStates))]
//     public static class GeyserStates_InitializeStates_Patch
//     {
//         public static void Postfix(Geyser.States __instance)
//         {
//             // 1) sorteio + boost, no início da erupção
//             __instance.erupt
//                 .Enter(smi => VolcanoRuntime.OnEruptionStart(smi.master))
//                 .Exit (smi => VolcanoRuntime.OnEruptionEnd  (smi.master));

//             // 2) cometas, só enquanto o emissor está de fato expelindo
//             __instance.erupt.erupting
//                 .Update((smi, dt) =>
//                 {
//                     if (VolcanoRuntime.IsViolent(smi.master))
//                         VolcanoRuntime.Burst(smi);
//                 }, UpdateRate.SIM_1000ms, false);
//         }
//     }

//     [HarmonyPatch(typeof(Comet), nameof(Comet.Sim33ms))]
//     public static class Comet_Sim33ms_Patch
//     {
//         private static void Prefix(Comet __instance, float dt)
//         {
//             if (__instance.EXHAUST_ELEMENT != SimHashes.Magma) return;

//             Vector2 v = __instance.Velocity;
//             v.y -= VolcanoRuntime.GRAVITY * dt;
//             __instance.Velocity = v;

//             __instance.GetComponent<KBatchedAnimController>().Rotation =
//                 -Vector2.SignedAngle(v, Vector2.down);
//         }
//     }
// }

//v3 - works nice
// using System;
// using System.Runtime.CompilerServices;
// using HarmonyLib;
// using UnityEngine;

// namespace ViolentVolcano
// {
//     public static class VolcanoRuntime
//     {
//         public const float GRAVITY           = 16f;
//         public const float MAGMA_VAPOR_LIMIT = 2356.85f;

//         private const float DEG2RAD            = 0.017453292f;
//         private const float TEMPERATURE_JITTER = 20f;
//         private const float SPAWN_HEIGHT       = 4f;
//         private const string MOD_ORIGIN_ID     = "ViolentVolcano";
//         private const float ROCK_GAS_MAX_MASS  = 2000f;

//         private sealed class EruptionRoll
//         {
//             public bool violent;
//             public bool hasModification;
//             public Geyser.GeyserModification modification;
//         }

//         private static readonly ConditionalWeakTable<Geyser, EruptionRoll> rolls =
//             new ConditionalWeakTable<Geyser, EruptionRoll>();

//         private static GameObject cometPrefab;
//         private static AccessTools.FieldRef<Comet, float> remainingTileDamageRef;

//         static VolcanoRuntime()
//         {
//             try
//             {
//                 remainingTileDamageRef = AccessTools.FieldRefAccess<Comet, float>("remainingTileDamage");
//             }
//             catch (Exception e)
//             {
//                 remainingTileDamageRef = null;
//                 Debug.LogWarning("[ViolentVolcano] campo remainingTileDamage nao encontrado: " +
//                                  "o dano a tiles nao vai escalar. " + e.Message);
//             }
//         }

//         public static ModOptions Cfg
//         {
//             get
//             {
//                 if (ViolentVolcanoMod.Config == null)
//                     ViolentVolcanoMod.Config = new ModOptions();
//                 return ViolentVolcanoMod.Config;
//             }
//         }

//         public static bool IsCandidate(Geyser geyser)
//         {
//             if (geyser == null || geyser.configuration == null) return false;
//             return geyser.configuration.typeId == "small_volcano"
//                 || geyser.configuration.typeId == "big_volcano";
//         }

//         // ---------- ciclo da erupção ----------

//         public static void OnEruptionStart(Geyser geyser)
//         {
//             if (!IsCandidate(geyser)) return;

//             rolls.Remove(geyser);

//             EruptionRoll roll = new EruptionRoll();
//             float chance = Mathf.Clamp((float)Cfg.ViolentChance, 0f, 100f);
//             roll.violent = UnityEngine.Random.value * 100f < chance;

//             if (roll.violent)
//                 ApplyMagmaBoost(geyser, roll);

//             rolls.Add(geyser, roll);
//         }

//         public static void OnEruptionEnd(Geyser geyser)
//         {
//             if (geyser == null) return;

//             if (rolls.TryGetValue(geyser, out EruptionRoll roll) && roll.hasModification)
//                 RemoveOurModifications(geyser);

//             rolls.Remove(geyser);
//         }

//         public static bool IsViolent(Geyser geyser)
//         {
//             if (geyser == null) return false;
//             return rolls.TryGetValue(geyser, out EruptionRoll r) && r.violent;
//         }

//         // ---------- magma extra ----------

//         private static void ApplyMagmaBoost(Geyser geyser, EruptionRoll roll)
//         {
//             float pct = Mathf.Clamp((float)Cfg.MassBonusPercent, 0f, 500f);
//             if (pct <= 0f) return;

//             roll.modification = new Geyser.GeyserModification
//             {
//                 originID = MOD_ORIGIN_ID,
//                 massPerCycleModifier = pct / 100f
//             };

//             geyser.AddModification(roll.modification);
//             roll.hasModification = true;
//         }

//         private static void RemoveOurModifications(Geyser geyser)
//         {
//             if (geyser.modifications == null) return;

//             for (int i = geyser.modifications.Count - 1; i >= 0; i--)
//             {
//                 Geyser.GeyserModification m = geyser.modifications[i];
//                 if (m.originID == MOD_ORIGIN_ID)
//                     geyser.RemoveModification(m);
//             }
//         }

//         // ---------- cometas ----------

//         private static GameObject GetCometPrefab()
//         {
//             if (cometPrefab != null) return cometPrefab;

//             cometPrefab = Assets.GetPrefab(MagmaCometConfig.ID);
//             if (cometPrefab == null)
//             {
//                 Debug.LogError("[ViolentVolcano] Assets.GetPrefab('" + MagmaCometConfig.ID +
//                                "') = null. Verifique IEntityConfig/GetDlcIds() no MagmaCometConfig.");
//             }
//             return cometPrefab;
//         }

//         public static void Burst(Geyser.StatesInstance smi)
//         {
//             Geyser master = smi.master;
//             if (master == null || master.configuration == null) return;

//             GameObject prefab = GetCometPrefab();
//             if (prefab == null) return;

//             ModOptions cfg = Cfg;

//             int   count      = Mathf.Clamp(cfg.CometCount, 1, 6);
//             float dmgPct     = Mathf.Clamp((float)cfg.DamagePercent, 0f, 200f) / 100f;
//             float tempOffset = Mathf.Clamp((float)cfg.TemperatureOffset, 0f, 100f);

//             // valores de referência vêm do prefab, nunca são alterados nele
//             Comet prefabComet        = prefab.GetComponent<Comet>();
//             int   baseEntityDamage   = prefabComet != null ? prefabComet.entityDamage : 0;
//             float baseTileDamage     = prefabComet != null ? prefabComet.totalTileDamage : 0f;

//             float emitRate = master.configuration.GetEmitRate();

//             // magma + offset, com ±20, sempre abaixo da vaporização do magma
//             float center = master.configuration.GetTemperature() + tempOffset;
//             float hi = Mathf.Min(center + TEMPERATURE_JITTER, MAGMA_VAPOR_LIMIT - 5f);
//             float lo = Mathf.Min(center - TEMPERATURE_JITTER, hi);

//             Vector3 origin   = master.transform.GetPosition() + Vector3.up * SPAWN_HEIGHT;
//             bool    createTiles = cfg.CreateNaturalTiles;
//             KPrefabID self   = master.GetComponent<KPrefabID>();

//             for (int i = 0; i < count; i++)
//             {
//                 GameObject go = Util.KInstantiate(prefab, origin, Quaternion.identity,
//                                                   null, null, true, 0);
//                 if (go == null) continue;

//                 Comet comet = go.GetComponent<Comet>();
//                 if (comet == null) { Util.KDestroyGameObject(go); continue; }

//                 // ⚠️ ANTES do SetActive: OnSpawn lê massRange / temperatureRange
//                 comet.massRange        = new Vector2(emitRate * 0.2f, emitRate * 0.3f);
//                 comet.temperatureRange = new Vector2(lo, hi);

//                 comet.entityDamage    = Mathf.Max(0, Mathf.RoundToInt(baseEntityDamage * dmgPct));
//                 comet.totalTileDamage = Mathf.Max(0f, baseTileDamage * dmgPct);

//                 // OnPrefabInit copiou o valor do template; sem isto o dano a tiles não muda
//                 if (remainingTileDamageRef != null)
//                     remainingTileDamageRef(comet) = comet.totalTileDamage;

//                 comet.ignoreObstacleForDamage.Set(self);
//                 if (!createTiles) comet.addTiles = 0;

//                 go.SetActive(true);

//                 // ângulo, velocidade e rotação (assimetria preservada do original)
//                 float deg = UnityEngine.Random.Range(
//                     30f + i * 40f - i * 10f,
//                     30f + (i + 1) * 40f + (3 - i) * 10f);

//                 float rad = deg * DEG2RAD;
//                 float vx  = -Mathf.Cos(rad) * 6f;
//                 vx = vx < 0f ? Mathf.Max(-5f, Mathf.Min(-1.5f, vx))
//                              : Mathf.Max(5f,  vx);

//                 comet.Velocity = new Vector2(vx, Mathf.Sin(rad) * 10f);

//                 KBatchedAnimController anim = go.GetComponent<KBatchedAnimController>();
//                 if (anim != null) anim.Rotation = -deg - 90f;
//             }
//         }

//         // ---------- gás de rocha ----------

//         public static void EmitRockGas(Geyser.StatesInstance smi, float dt)
//         {
//             int pct = Mathf.Clamp(Cfg.RockGasPercent, 0, 100);
//             if (pct <= 0) return;

//             Geyser master = smi.master;
//             if (master == null || master.configuration == null) return;

//             Element rockGas = ElementLoader.FindElementByHash(SimHashes.RockGas);
//             if (rockGas == null) return;

//             int cell = Grid.OffsetCell(Grid.PosToCell(master.gameObject),
//                                        master.outputOffset.x, master.outputOffset.y);
//             if (!Grid.IsValidCell(cell)) return;
//             if (Grid.Solid[cell]) return;
//             if (Grid.Mass[cell] > ROCK_GAS_MAX_MASS) return;

//             float mass = master.configuration.GetEmitRate() * (pct / 100f) * Mathf.Max(dt, 0.1f);
//             if (mass <= 0f) return;

//             float temp = Mathf.Max(MAGMA_VAPOR_LIMIT + 200f, rockGas.defaultValues.temperature);

//             SimMessages.EmitMass(cell, rockGas.idx, mass, temp, byte.MaxValue, 0, -1);
//         }
//     }

//     [HarmonyPatch(typeof(Geyser.States), nameof(Geyser.States.InitializeStates))]
//     public static class GeyserStates_InitializeStates_Patch
//     {
//         public static void Postfix(Geyser.States __instance)
//         {
//             // 1) sorteio + boost de magma, no início da erupção
//             __instance.erupt
//                 .Enter(smi => VolcanoRuntime.OnEruptionStart(smi.master))
//                 .Exit (smi => VolcanoRuntime.OnEruptionEnd  (smi.master));

//             // 2) cometas e gás de rocha, só enquanto o emissor está expelindo
//             __instance.erupt.erupting
//                 .Update((smi, dt) =>
//                 {
//                     if (!VolcanoRuntime.IsViolent(smi.master)) return;
//                     VolcanoRuntime.Burst(smi);
//                     VolcanoRuntime.EmitRockGas(smi, dt);
//                 }, UpdateRate.SIM_1000ms, false);
//         }
//     }

//     [HarmonyPatch(typeof(Comet), nameof(Comet.Sim33ms))]
//     public static class Comet_Sim33ms_Patch
//     {
//         private static void Prefix(Comet __instance, float dt)
//         {
//             if (__instance.EXHAUST_ELEMENT != SimHashes.Magma) return;

//             Vector2 v = __instance.Velocity;
//             v.y -= VolcanoRuntime.GRAVITY * dt;
//             __instance.Velocity = v;

//             __instance.GetComponent<KBatchedAnimController>().Rotation =
//                 -Vector2.SignedAngle(v, Vector2.down);
//         }
//     }
// }

using System;
using System.Runtime.CompilerServices;
using HarmonyLib;
using UnityEngine;

namespace ViolentVolcano
{
    public static class VolcanoRuntime
    {
        public const float GRAVITY = 16f;
        public const float MAGMA_VAPOR_LIMIT = 2356.85f;

        private const float DEG2RAD = 0.017453292f;
        private const float TEMPERATURE_JITTER = 20f;
        private const float SPAWN_HEIGHT = 4f;
        private const string MOD_ORIGIN_ID = "ViolentVolcano";
        private const float ROCK_GAS_MAX_MASS = 2000f;

        private sealed class EruptionRoll
        {
            public bool violent;
            public bool hasModification;
            public Geyser.GeyserModification modification;
        }

        private static readonly ConditionalWeakTable<Geyser, EruptionRoll> rolls =
            new ConditionalWeakTable<Geyser, EruptionRoll>();

        private static GameObject cometPrefab;
        private static AccessTools.FieldRef<Comet, float> remainingTileDamageRef;

        static VolcanoRuntime()
        {
            try
            {
                remainingTileDamageRef = AccessTools.FieldRefAccess<Comet, float>("remainingTileDamage");
            }
            catch (Exception e)
            {
                remainingTileDamageRef = null;
                Debug.LogWarning("[ViolentVolcano] campo remainingTileDamage nao encontrado: " +
                                 "o dano a tiles nao vai escalar. " + e.Message);
            }
        }

        /// <summary>
        /// Saída do vulcão está tampada ou pressurizada?
        /// Usa geometria, não emitter.isEmitterBlocked: no Enter do erupt esse campo
        /// ainda carrega o valor do ciclo anterior.
        /// </summary>
        public static bool IsVentBlocked(Geyser geyser)
        {
            if (geyser == null || geyser.gameObject == null) return false;

            int cell = Grid.OffsetCell(
                Grid.PosToCell(geyser.gameObject),
                geyser.outputOffset.x,
                geyser.outputOffset.y);

            if (!Grid.IsValidCell(cell)) return true;
            if (Grid.Solid[cell]) return true;

            ElementEmitter emitter = geyser.GetComponent<ElementEmitter>();
            if (emitter != null)
            {
                if (emitter.isEmitterBlocked) return true;
                if (emitter.maxPressure > 0f && Grid.Mass[cell] >= emitter.maxPressure)
                    return true;
            }
            return false;
        }

        public static ModOptions Cfg
        {
            get
            {
                if (ViolentVolcanoMod.Config == null)
                    ViolentVolcanoMod.Config = new ModOptions();
                return ViolentVolcanoMod.Config;
            }
        }

        public static bool IsCandidate(Geyser geyser)
        {
            if (geyser == null || geyser.configuration == null) return false;
            return geyser.configuration.typeId == "small_volcano"
                || geyser.configuration.typeId == "big_volcano";
        }

        // ---------- ciclo da erupção ----------

        // public static void OnEruptionStart(Geyser geyser)
        // {
        //     if (!IsCandidate(geyser)) return;

        //     rolls.Remove(geyser);

        //     EruptionRoll roll = new EruptionRoll();
        //     float chance = Mathf.Clamp((float)Cfg.ViolentChance, 0f, 100f);
        //     roll.violent = UnityEngine.Random.value * 100f < chance;

        //     if (roll.violent)
        //         ApplyMagmaBoost(geyser, roll);

        //     rolls.Add(geyser, roll);
        // }

        // public static void OnEruptionEnd(Geyser geyser)
        // {
        //     if (geyser == null) return;

        //     if (rolls.TryGetValue(geyser, out EruptionRoll roll) && roll.hasModification)
        //         RemoveOurModifications(geyser);

        //     rolls.Remove(geyser);
        // }

        public static void OnEruptionStart(Geyser geyser)
        {
            if (!IsCandidate(geyser)) return;

            rolls.Remove(geyser);

            EruptionRoll roll = new EruptionRoll();
            float chance = Mathf.Clamp((float)Cfg.ViolentChance, 0f, 100f);
            roll.violent = UnityEngine.Random.value * 100f < chance;

            // if (roll.violent)
            // {
            //     ApplyMagmaBoost(geyser, roll);

            //     if (Cfg.NotifyViolentEruption)
            //     {
            //         try { VolcanoNotifications.NotifyViolentEruption(geyser); }
            //         catch (Exception e)
            //         { Debug.LogWarning("[ViolentVolcano] notificacao falhou: " + e); }
            //     }
            // }
            if (roll.violent)
            {
                ApplyMagmaBoost(geyser, roll);

                if (Cfg.NotifyViolentEruption)
                {
                    // vulcão enterrado/pressurizado gera erupção que não produz nada:
                    // avisar o jogador seria ruído, não informação.
                    bool blocked = IsVentBlocked(geyser);

                    if (!(blocked && Cfg.SuppressNotificationWhenBlocked))
                    {
                        try { VolcanoNotifications.NotifyViolentEruption(geyser); }
                        catch (Exception e)
                        { Debug.LogWarning("[ViolentVolcano] notificacao falhou: " + e); }
                    }
                }
            }

            rolls.Add(geyser, roll);
        }

        public static void OnEruptionEnd(Geyser geyser)
        {
            if (geyser == null) return;

            if (rolls.TryGetValue(geyser, out EruptionRoll roll) && roll.hasModification)
                RemoveOurModifications(geyser);

            VolcanoNotifications.Clear(geyser);
            rolls.Remove(geyser);
        }

        public static bool IsViolent(Geyser geyser)
        {
            if (geyser == null) return false;
            return rolls.TryGetValue(geyser, out EruptionRoll r) && r.violent;
        }

        // ---------- magma extra ----------

        private static void ApplyMagmaBoost(Geyser geyser, EruptionRoll roll)
        {
            float pct = Mathf.Clamp((float)Cfg.MassBonusPercent, 0f, 500f);
            if (pct <= 0f) return;

            roll.modification = new Geyser.GeyserModification
            {
                originID = MOD_ORIGIN_ID,
                massPerCycleModifier = pct / 100f
            };

            geyser.AddModification(roll.modification);
            roll.hasModification = true;
        }

        private static void RemoveOurModifications(Geyser geyser)
        {
            if (geyser.modifications == null) return;

            for (int i = geyser.modifications.Count - 1; i >= 0; i--)
            {
                Geyser.GeyserModification m = geyser.modifications[i];
                if (m.originID == MOD_ORIGIN_ID)
                    geyser.RemoveModification(m);
            }
        }

        // ---------- cometas ----------

        private static GameObject GetCometPrefab()
        {
            if (cometPrefab != null) return cometPrefab;

            cometPrefab = Assets.GetPrefab(MagmaCometConfig.ID);
            if (cometPrefab == null)
            {
                Debug.LogError("[ViolentVolcano] Assets.GetPrefab('" + MagmaCometConfig.ID +
                               "') = null. Verifique IEntityConfig/GetDlcIds() no MagmaCometConfig.");
            }
            return cometPrefab;
        }



        public static void Burst(Geyser.StatesInstance smi)
        {
            Geyser master = smi.master;
            if (master == null || master.configuration == null) return;

            GameObject prefab = GetCometPrefab();
            if (prefab == null) return;

            ModOptions cfg = Cfg;

            int count = Mathf.Clamp(cfg.CometCount, 1, 6);      // seu valor
            float dmgPct = Mathf.Clamp((float)cfg.DamagePercent, 0f, 200f) / 100f;  // seu valor
            float tempOffset = Mathf.Clamp((float)cfg.TemperatureOffset, 0f, 100f);
            float massKg = Mathf.Clamp((float)cfg.CometMassKg, 10f, 200f);

            Comet prefabComet = prefab.GetComponent<Comet>();
            int baseEntityDamage = prefabComet != null ? prefabComet.entityDamage : 0;
            float baseTileDamage = prefabComet != null ? prefabComet.totalTileDamage : 0f;

            // meteoro QUENTE: magma + offset, ±20. Sem teto — o corpo não derrete.
            float center = master.configuration.GetTemperature() + tempOffset;
            float hi = center + TEMPERATURE_JITTER;
            float lo = center - TEMPERATURE_JITTER;

            Vector3 origin = master.transform.GetPosition() + Vector3.up * SPAWN_HEIGHT;
            bool createTiles = cfg.CreateNaturalTiles;
            KPrefabID self = master.GetComponent<KPrefabID>();

            for (int i = 0; i < count; i++)
            {
                GameObject go = Util.KInstantiate(prefab, origin, Quaternion.identity,
                                                  null, null, true, 0);
                if (go == null) continue;

                Comet comet = go.GetComponent<Comet>();
                if (comet == null) { Util.KDestroyGameObject(go); continue; }

                // ⚠️ ANTES do SetActive: OnSpawn lê massRange / temperatureRange
                comet.massRange = new Vector2(massKg * 0.8f, massKg * 1.2f);
                comet.temperatureRange = new Vector2(lo, hi);
                comet.explosionTemperatureRange = new Vector2(lo, hi);   // tile herda a temperatura

                comet.entityDamage = Mathf.Max(0, Mathf.RoundToInt(baseEntityDamage * dmgPct));
                comet.totalTileDamage = Mathf.Max(0f, baseTileDamage * dmgPct);

                if (remainingTileDamageRef != null)
                    remainingTileDamageRef(comet) = comet.totalTileDamage;

                comet.ignoreObstacleForDamage.Set(self);
                if (!createTiles) comet.addTiles = 0;

                go.SetActive(true);

                float deg = UnityEngine.Random.Range(
                    30f + i * 40f - i * 10f,
                    30f + (i + 1) * 40f + (3 - i) * 10f);

                float rad = deg * DEG2RAD;
                float vx = -Mathf.Cos(rad) * 6f;
                vx = vx < 0f ? Mathf.Max(-5f, Mathf.Min(-1.5f, vx))
                             : Mathf.Max(5f, vx);

                comet.Velocity = new Vector2(vx, Mathf.Sin(rad) * 10f);

                KBatchedAnimController anim = go.GetComponent<KBatchedAnimController>();
                if (anim != null) anim.Rotation = -deg - 90f;
            }
        }

        // ---------- gás de rocha ----------

        public static void EmitRockGas(Geyser.StatesInstance smi, float dt)
        {
            int pct = Mathf.Clamp(Cfg.RockGasPercent, 0, 100);
            if (pct <= 0) return;

            Geyser master = smi.master;
            if (master == null || master.configuration == null) return;

            Element rockGas = ElementLoader.FindElementByHash(SimHashes.RockGas);
            if (rockGas == null) return;

            int cell = Grid.OffsetCell(Grid.PosToCell(master.gameObject),
                                       master.outputOffset.x, master.outputOffset.y);
            if (!Grid.IsValidCell(cell)) return;
            if (Grid.Solid[cell]) return;
            if (Grid.Mass[cell] > ROCK_GAS_MAX_MASS) return;

            float mass = master.configuration.GetEmitRate() * (pct / 100f) * Mathf.Max(dt, 0.1f);
            if (mass <= 0f) return;

            float temp = Mathf.Max(MAGMA_VAPOR_LIMIT + 200f, rockGas.defaultValues.temperature);

            SimMessages.EmitMass(cell, rockGas.idx, mass, temp, byte.MaxValue, 0, -1);
        }
    }

    [HarmonyPatch(typeof(Geyser.States), nameof(Geyser.States.InitializeStates))]
    public static class GeyserStates_InitializeStates_Patch
    {
        public static void Postfix(Geyser.States __instance)
        {
            // 1) sorteio + boost de magma, no início da erupção
            __instance.erupt
                .Enter(smi => VolcanoRuntime.OnEruptionStart(smi.master))
                .Exit(smi => VolcanoRuntime.OnEruptionEnd(smi.master));

            // 2) cometas e gás de rocha, só enquanto o emissor está expelindo
            __instance.erupt.erupting
                .Update((smi, dt) =>
                {
                    if (!VolcanoRuntime.IsViolent(smi.master)) return;
                    VolcanoRuntime.Burst(smi);
                    VolcanoRuntime.EmitRockGas(smi, dt);
                }, UpdateRate.SIM_1000ms, false);

            // 3) cometas mesmo pressurizado: erupção enterrada deixa de ser desperdício
            __instance.erupt.overpressure
                .Update((smi, dt) =>
                {
                    if (!VolcanoRuntime.Cfg.CometsWhenBlocked) return;
                    if (!VolcanoRuntime.IsViolent(smi.master)) return;
                    VolcanoRuntime.Burst(smi);
                    VolcanoRuntime.EmitRockGas(smi, dt);
                }, UpdateRate.SIM_1000ms, false);
        }
    }

    [HarmonyPatch(typeof(Comet), nameof(Comet.Sim33ms))]
    public static class Comet_Sim33ms_Patch
    {
        private static void Prefix(Comet __instance, float dt)
        {
            if (__instance.EXHAUST_ELEMENT != SimHashes.Magma) return;

            Vector2 v = __instance.Velocity;
            v.y -= VolcanoRuntime.GRAVITY * dt;
            __instance.Velocity = v;

            __instance.GetComponent<KBatchedAnimController>().Rotation =
                -Vector2.SignedAngle(v, Vector2.down);
        }
    }
}