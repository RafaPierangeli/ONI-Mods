using UnityEngine;

namespace DecorDeath
{
    internal readonly struct DecorDeathProfile
    {
        internal readonly float MinDecor;
        internal readonly float BaseDamage;
        internal readonly float DamageScale;
        internal readonly float DecorStep;
        internal readonly float MaxDamage;
        internal readonly float DamageInterval;
        internal readonly bool DamageEnabled;

        internal DecorDeathProfile(
            float minDecor, float baseDamage, float damageScale,
            float decorStep, float maxDamage, float damageInterval, bool damageEnabled)
        {
            this.MinDecor = minDecor;
            this.BaseDamage = baseDamage;
            this.DamageScale = damageScale;
            this.DecorStep = decorStep;
            this.MaxDamage = maxDamage;
            this.DamageInterval = damageInterval;
            this.DamageEnabled = damageEnabled;
        }

        // Usado se a config falhar ao carregar. Nunca lanca.
        internal static DecorDeathProfile Default => new DecorDeathProfile(
            -500f, 2f, 1f, 50f, 20f, 5f, true);

            internal float ComputeDamage(float decor)
{
    // Acima do limiar nao ha dano. No limiar exato, ja comeca.
    if (decor > this.MinDecor)
    {
        return 0f;
    }

    // Quantos degraus abaixo do limiar.
    int tiers = 0;
    if (this.DecorStep > 0f)
    {
        tiers = Mathf.Max(0, Mathf.FloorToInt((this.MinDecor - decor) / this.DecorStep));
    }

    float damage = this.BaseDamage + tiers * this.DamageScale;

    // Teto de seguranca: sem isso, decor de -2000 vira dano letal em segundos.
    return Mathf.Clamp(damage, 0f, this.MaxDamage);
}
    }
}