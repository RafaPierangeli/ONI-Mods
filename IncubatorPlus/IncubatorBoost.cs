// using HarmonyLib;
// using Klei.AI;
// using UnityEngine;

// namespace IncubatorPlus
// {
//     public static class IncubatorBoost
//     {
//         public static void Refresh(EggIncubator incubator)
//         {
//             if (incubator == null) return;

//             GameObject egg = incubator.Occupant;
//             if (egg == null) return;

//             Amounts amounts = egg.GetAmounts();
//             if (amounts == null) return;
//             if (amounts.Get(Db.Get().Amounts.Incubation) == null) return;  // bebê não é ovo

//             Klei.AI.Effects effects = egg.GetComponent<Klei.AI.Effects>();
//             if (effects == null) return;

//             bool active = IsActive(incubator);
//             bool has    = effects.HasEffect(IncubatorPlusEffects.IncubatorBonusID);

//             if (active && !has)
//                 effects.Add(IncubatorPlusEffects.IncubatorBonusID, false);   // false = não salva
//             else if (!active && has)
//                 effects.Remove(IncubatorPlusEffects.IncubatorBonusID);
//         }

//         public static void Strip(GameObject egg)
//         {
//             if (egg == null) return;

//             Klei.AI.Effects effects = egg.GetComponent<Klei.AI.Effects>();
//             if (effects != null) effects.Remove(IncubatorPlusEffects.IncubatorBonusID);
//         }

//         private static bool IsActive(EggIncubator incubator)
//         {
//             Operational operational = incubator.GetComponent<Operational>();
//             return operational == null || operational.IsOperational;
//         }
//     }
// }

using System.Collections.Generic;
using HarmonyLib;
using Klei.AI;
using UnityEngine;

namespace IncubatorPlus
{
    public static class IncubatorBoost
    {
        public static void Refresh(EggIncubator incubator)
        {
            if (incubator == null) return;

            GameObject egg = incubator.Occupant;
            if (egg == null) return;

            Amounts amounts = egg.GetAmounts();
            if (amounts == null || amounts.Get(Db.Get().Amounts.Incubation) == null) return;

            Klei.AI.Effects effects = egg.GetComponent<Klei.AI.Effects>();
            if (effects == null) return;

            Sync(effects, IncubatorPlusEffects.IncubatorBonusID, IsPowered(incubator));
            Sync(effects, IncubatorPlusEffects.IncubatorRoomBonusID, IsInIncubatorRoom(incubator));
            Sync(effects, IncubatorPlusEffects.IncubatorWildnessDownID, IsInIncubatorRoom(incubator));
        }

        private static void Sync(Klei.AI.Effects effects, string id, bool shouldHave)
        {
            bool has = effects.HasEffect(id);

            if (shouldHave && !has)
                effects.Add(id, false);   // false = não serializa
            else if (!shouldHave && has)
                effects.Remove(id);
        }

        private static bool IsPowered(EggIncubator incubator)
        {
            Operational operational = incubator.GetComponent<Operational>();
            return operational == null || operational.IsOperational;
        }

        private static bool IsInIncubatorRoom(EggIncubator incubator)
        {
            RoomProber prober = Game.Instance != null ? Game.Instance.roomProber : null;
            if (prober == null) return false;

            Room room = prober.GetRoomOfGameObject(incubator.gameObject);
            if (room == null || room.roomType == null) return false;

            return room.roomType.Id == IncubatorRoom.ID;
        }

        public static void Strip(GameObject egg)
        {
            if (egg == null) return;

            Klei.AI.Effects effects = egg.GetComponent<Klei.AI.Effects>();
            if (effects == null) return;

            effects.Remove(IncubatorPlusEffects.IncubatorBonusID);
            effects.Remove(IncubatorPlusEffects.IncubatorRoomBonusID);
            effects.Remove(IncubatorPlusEffects.IncubatorWildnessDownID);
        }
    }
}