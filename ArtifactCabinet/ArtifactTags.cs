using System;
using System.Collections.Generic;

namespace ArtifactCabinet
{
	internal static class Artifacts
	{
		internal const string PREFIX = "artifact_";

		internal static readonly Tag[] AllPrefabs = new Tag[]
		{
			"artifact_sandstone".ToTag(), "artifact_sink".ToTag(),
			"artifact_rubikscube".ToTag(), "artifact_officemug".ToTag(),
			"artifact_obelisk".ToTag(), "artifact_okayxray".ToTag(),
			"artifact_blender".ToTag(), "artifact_moldavite".ToTag(),
			"artifact_vhs".ToTag(), "artifact_saxophone".ToTag(),
			"artifact_modernart".ToTag(), "artifact_ameliaswatch".ToTag(),
			"artifact_teapot".ToTag(), "artifact_brickphone".ToTag(),
			"artifact_robotarm".ToTag(), "artifact_shieldgenerator".ToTag(),
			"artifact_bioluminescentrock".ToTag(), "artifact_stethoscope".ToTag(),
			"artifact_eggrock".ToTag(), "artifact_hatchfossil".ToTag(),
			"artifact_rocktornado".ToTag(), "artifact_pacupercolator".ToTag(),
			"artifact_magmalamp".ToTag(), "artifact_dnamodel".ToTag(),
			"artifact_rainboweggrock".ToTag(), "artifact_plasmalamp".ToTag(),
			"artifact_solarsystem".ToTag(), "artifact_honeyjar".ToTag(),
			"artifact_reactormodel".ToTag(), "artifact_grubstatue".ToTag(),
			"artifact_moodring".ToTag(), "artifact_oracle".ToTag(),
			"artifact_moonmoonmoon".ToTag(),
		};

		/// <summary>Simbolos do kanim. Inclui as duas variantes da lampada.</summary>
		internal static readonly string[] AllSymbols = new string[]
		{
			"artifact_ameliaswatch", "artifact_bioluminescentrock",
			"artifact_blender", "artifact_brickphone", "artifact_dnamodel",
			"artifact_eggrock", "artifact_grubstatue", "artifact_hatchfossil",
			"artifact_honeyjar", "artifact_malamp", "artifact_magmalamp",
			"artifact_modernart", "artifact_moldavite", "artifact_moodring",
			"artifact_moonmoonmoon", "artifact_obelisk", "artifact_officemug",
			"artifact_okayxray", "artifact_oracle", "artifact_pacupercolator",
			"artifact_plasmalamp", "artifact_rainboweggrock", "artifact_reactormodel",
			"artifact_robotarm", "artifact_rocktornado", "artifact_rubikscube",
			"artifact_sandstone", "artifact_saxophone", "artifact_shieldgenerator",
			"artifact_sink", "artifact_solarsystem", "artifact_stethoscope",
			"artifact_teapot", "artifact_vhs",
		};

		internal static bool IsArtifact(Tag tag)
		{
			for (int i = 0; i < AllPrefabs.Length; i++)
				if (AllPrefabs[i] == tag) return true;
			return false;
		}

		/// <summary>
		/// Prefab -> simbolo do kanim. Casamento exato e, se falhar, por
		/// continencia (magmalamp contem malamp).
		/// </summary>
		internal static string SymbolFor(Tag prefabTag)
		{
			string id = prefabTag.ToString();
			if (string.IsNullOrEmpty(id)) return null;

			string probe = id.StartsWith(PREFIX) ? id.Substring(PREFIX.Length) : id;

			string exact = PREFIX + probe;
			for (int i = 0; i < AllSymbols.Length; i++)
				if (AllSymbols[i] == exact) return exact;

			string best = null;
			int bestLen = 0;
			for (int i = 0; i < AllSymbols.Length; i++)
			{
				string sid = AllSymbols[i].Substring(PREFIX.Length);
				if (probe.IndexOf(sid, StringComparison.Ordinal) >= 0 && sid.Length > bestLen)
				{
					best = AllSymbols[i];
					bestLen = sid.Length;
				}
			}
			return best;
		}
	}
}