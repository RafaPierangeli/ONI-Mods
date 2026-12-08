using HarmonyLib;
using System.Collections.Generic;

namespace NewSkills
{
    
    public static class LongReachPrecondition
    {
        public static readonly Chore.Precondition Instance = new Chore.Precondition
        {
            id = "LongReachSkill.Reach",
            description = ModStrings.CHORE.DESCRIPTION,
            sortOrder = -100,
            canExecuteOnAnyThread = false,
            fn = Check
        };

        private static bool Check(ref Chore.Precondition.Context context, object data)
{
    var workable = context.chore?.target as Workable;
    if (workable == null)
        return true;
    if (!(workable is Diggable) && !(workable is Constructable) && !(workable is Deconstructable))
        return true;

    var navigator = context.consumerState.navigator;
    if (navigator == null)
        return true;

    // Com o perk, o vanilla decide (nossa mensagem não se aplica).
    if (LongArmsState.HasPerk(navigator))
        return true;

    int cell = workable.GetCell();
    if (!Grid.IsValidCell(cell))
        return true;

    IReadOnlyList<CellOffset> offsets = workable.GetOffsets(cell);

    // Alcançabilidade REAL, células vanilla e estendidas separadas.
    // CanReach(int) é a sobrecarga de célula única — NÃO passa pelo nosso
    // filtro de lista, então mede o que o dupe alcançaria SE tivesse a skill.
    bool vanillaReachable = false;
    bool extendedReachable = false;
    for (int i = 0; i < offsets.Count; i++)
    {
        CellOffset o = offsets[i];
        int workCell = Grid.OffsetCell(cell, o);
        if (!Grid.IsValidCell(workCell))
            continue;
        if (!navigator.CanReach(workCell))
            continue;
        if (LongArmsFilter.InVanillaRange(o))
        {
            vanillaReachable = true;
            break; // alcançável pelo vanilla: decisão tomada, sem iterar o resto
        }
        extendedReachable = true;
    }

    // 1. Alcançável pelo vanilla -> deixa o vanilla decidir (sem interferir).
    if (vanillaReachable)
        return true;

    // 2. Só alcançável pela rota estendida -> a skill resolveria:
    //    falha com a mensagem "Requer Braços Longos".
    if (extendedReachable)
        return false;

    // 3. Nada alcançável, nem com skill -> impossível de verdade:
    //    passa ao vanilla, que exibe "Inalcançável" (mensagem correta).
    return true;
}
    }

    // Injeta a pré-condição nos chores-alvo no momento da criação.
    [HarmonyPatch(typeof(ChoreProvider), "AddChore")]
    public static class AddReachPreconditionPatch
    {
        public static void Postfix(Chore chore)
        {
            if (chore == null)
                return;
            var target = chore.target as Workable;
            if (target == null)
                return;
            if (!(target is Diggable) && !(target is Constructable) && !(target is Deconstructable))
                return;
            chore.AddPrecondition(LongReachPrecondition.Instance, null);
        }
    }
}