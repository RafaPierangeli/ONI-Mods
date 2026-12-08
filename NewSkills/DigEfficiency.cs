using UnityEngine;

namespace NewSkills
{
    public static class DigEfficiency
    {
        public const int BaseYieldPct = 50;
        public const int MaxExcavationPct = 15;
        public const int OptimizedPct = 5;
        public const int SuperOptimizedPct = 10;
        public const int UltraOptimizedPct = 20;

        public static int ExcavationPct(float digging)
        {
            return Mathf.Min(Mathf.FloorToInt(digging / 2f), MaxExcavationPct);
        }

        public static int PerkPct(GameObject dup)
        {
            MinionResume resume = dup.GetComponent<MinionResume>();
            if (resume == null)
                return 0;

            int pct = 0;
            if (resume.HasPerk("OptimizedDigging"))      pct += OptimizedPct;
            if (resume.HasPerk("SuperOptimizedDigging")) pct += SuperOptimizedPct;
            if (resume.HasPerk("UltraOptimizedDigging")) pct += UltraOptimizedPct;
            return pct;
        }

        // Total usado pelo rendimento e pela tooltip.
        public static int TotalPct(GameObject dup, float diggingValue)
        {
            return Mathf.Clamp(BaseYieldPct + ExcavationPct(diggingValue) + PerkPct(dup), 0, 100);
        }
    }
}