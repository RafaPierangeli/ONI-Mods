using System;
using System.Reflection;
using HarmonyLib;
using UnityEngine;

namespace AutoSweeperPlus
{
	internal static class ArmVisuals
	{
		internal static bool Enabled { get; private set; }
		internal static bool SimGuardInstalled { get; private set; }

		private delegate void RotateArmFn(SolidTransferArm arm, Vector3 dir, bool warp, float dt);
		private delegate void ArmVoidFn(SolidTransferArm arm);

		private static RotateArmFn rotateArm;
		private static MethodInfo setArmAnim;
		private static object[] idleArgs;
		private static object[] pickupArgs;
		private static ArmVoidFn startRotateSound;
		private static ArmVoidFn stopRotateSound;
		private static AccessTools.FieldRef<SolidTransferArm, bool> rotationCompleteRef;
		private static bool hasRotationComplete;

		internal static void Install(Harmony harmony)
		{
			Type armType = typeof(SolidTransferArm);

			try
			{
				MethodInfo sim = armType.GetMethod("Sim",
					BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic,
					null, Type.EmptyTypes, null);

				if (sim != null)
				{
					harmony.Patch(sim, new HarmonyMethod(typeof(ArmVisuals), nameof(Sim_Prefix)));
					SimGuardInstalled = true;
				}
				else
				{
					AutoSweeperPlusMod.Warn("SolidTransferArm.Sim nao encontrado.");
				}
			}
			catch (Exception e)
			{
				AutoSweeperPlusMod.Warn("Patch de Sim falhou: " + e.Message);
			}

			try
			{
				MethodInfo rotate = armType.GetMethod("RotateArm",
					BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic,
					null, new[] { typeof(Vector3), typeof(bool), typeof(float) }, null);

				MethodInfo render = armType.GetMethod("RenderEveryTick",
					BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic,
					null, new[] { typeof(float) }, null);

				Type armAnimType = armType.GetNestedType("ArmAnim",
					BindingFlags.Public | BindingFlags.NonPublic);

				setArmAnim = armAnimType == null ? null : armType.GetMethod("SetArmAnim",
					BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic,
					null, new[] { armAnimType }, null);

				MethodInfo startSound = armType.GetMethod("StartRotateSound",
					BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic,
					null, Type.EmptyTypes, null);

				MethodInfo stopSound = armType.GetMethod("StopRotateSound",
					BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic,
					null, Type.EmptyTypes, null);

				try
				{
					rotationCompleteRef = AccessTools.FieldRefAccess<SolidTransferArm, bool>("rotation_complete");
					hasRotationComplete = rotationCompleteRef != null;
				}
				catch
				{
					rotationCompleteRef = null;
					hasRotationComplete = false;
				}

				string missing = "";
				if (rotate == null) missing += " RotateArm";
				if (setArmAnim == null) missing += " SetArmAnim";
				if (render == null) missing += " RenderEveryTick";

				if (missing.Length > 0)
				{
					AutoSweeperPlusMod.Warn("Animacao do braco indisponivel (falta" + missing + ").");
					return;
				}

				rotateArm = (RotateArmFn)Delegate.CreateDelegate(typeof(RotateArmFn), rotate);

				if (startSound != null)
					startRotateSound = (ArmVoidFn)Delegate.CreateDelegate(typeof(ArmVoidFn), startSound);
				if (stopSound != null)
					stopRotateSound = (ArmVoidFn)Delegate.CreateDelegate(typeof(ArmVoidFn), stopSound);

				idleArgs = new object[] { Enum.Parse(armAnimType, "Idle") };
				pickupArgs = new object[] { Enum.Parse(armAnimType, "Pickup") };

				harmony.Patch(render, new HarmonyMethod(typeof(ArmVisuals), nameof(RenderEveryTick_Prefix)));

				Enabled = true;

				if (!hasRotationComplete)
					AutoSweeperPlusMod.Warn(
						"rotation_complete ausente; usando 0.6 s como tempo de giro.");
			}
			catch (Exception e)
			{
				Enabled = false;
				AutoSweeperPlusMod.Warn("Animacao do braco desligada: " + e.Message);
			}
		}

		internal static void Disable(Exception e)
		{
			if (!Enabled)
				return;
			Enabled = false;
			AutoSweeperPlusMod.Warn("Erro na animacao, desligando: " + (e != null ? e.ToString() : ""));
		}

		internal static void RotateArm(SolidTransferArm arm, Vector3 dir, float dt)
		{
			rotateArm?.Invoke(arm, dir, false, dt);
		}

		internal static void SetIdleAnim(SolidTransferArm arm)
		{
			setArmAnim?.Invoke(arm, idleArgs);
		}

		internal static void SetPickupAnim(SolidTransferArm arm)
		{
			setArmAnim?.Invoke(arm, pickupArgs);
		}

		internal static void StartRotateSound(SolidTransferArm arm)
		{
			startRotateSound?.Invoke(arm);
		}

		internal static void StopRotateSound(SolidTransferArm arm)
		{
			stopRotateSound?.Invoke(arm);
		}

		internal static bool TryGetRotationComplete(SolidTransferArm arm, out bool complete)
		{
			complete = false;
			if (!hasRotationComplete || rotationCompleteRef == null || arm == null)
				return false;

			try
			{
				complete = rotationCompleteRef(arm);
				return true;
			}
			catch
			{
				return false;
			}
		}

		private static bool Sim_Prefix(SolidTransferArm __instance)
		{
			SweeperHarvester harvester = SweeperHarvester.Get(__instance);
			return harvester == null || !harvester.IsHarvesting;
		}

		private static bool RenderEveryTick_Prefix(SolidTransferArm __instance, float dt)
		{
			if (!Enabled)
				return true;

			SweeperHarvester harvester = SweeperHarvester.Get(__instance);
			if (harvester == null || !harvester.ControlsArm)
				return true;

			try
			{
				harvester.DriveArm(dt);
				return false;
			}
			catch (Exception e)
			{
				Disable(e);
				return true;
			}
		}
	}
}