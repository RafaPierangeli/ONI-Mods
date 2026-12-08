// using UnityEngine;

// namespace NewSkills
// {
//     public static class HatRegistration
//     {
//         // Deve ser igual ao skill.hat da skill
//         public const string HatId = "hat_stymulus";

//         // Nome REAL do asset: o arquivo precisa terminar em _kanim
//         public const string AnimName = "ns_hats_stymulus_kanim"; // ajuste para o nome real

//         // Símbolo dentro do kanim (confirmado no Krane)
//         public const string SourceSymbolName = "ns_hats_stymulus";

//         public const string SourceSymbolName1 = "hat_stymulus";

//         public static bool Register()
//         {
//             var slot = Db.Get().AccessorySlots.Hat;
//             if (slot.Lookup(HatId) != null)
//                 return true;

//             KAnimFile anim = Assets.GetAnim(AnimName);
//             if (anim == null)
//             {
//                 Debug.LogWarning("[NewSkills] Kanim não encontrado: " + AnimName);
//                 return false;
//             }

//             KAnim.Build build = anim.GetData().build;
//             KAnim.Build.Symbol symbol = null;
//             foreach (KAnim.Build.Symbol s in build.symbols)
//             {
//                 if (HashCache.Get().Get(s.hash) == SourceSymbolName1)
//                 {
//                     symbol = s;
//                     break;
//                 }
//             }

//             if (symbol == null)
//             {
//                 Debug.LogWarning("[NewSkills] Símbolo '" + SourceSymbolName1 + "' não existe em " + AnimName);
//                 return false;
//             }

//             // batchTag do PRÓPRIO arquivo que contém o símbolo, não do slot
//             var accessory = new Accessory(
//                 HatId,
//                 Db.Get().Accessories,   // pai correto (como no vanilla)
//                 slot,
//                 anim.batchTag,
//                 symbol,
//                 anim,
//                 null);

//             slot.accessories.Add(accessory);
//             HashCache.Get().Add(accessory.IdHash.HashValue, accessory.Id);
//             return true;
//         }
//     }
// }

using UnityEngine;

namespace NewSkills
{
    public sealed class HatDefinition
    {
        public readonly string HatId;      // igual ao skill.hat
        public readonly string AnimName;   // nome do kanim, termina em _kanim
        public readonly string SymbolName; // símbolo dentro do build

        public HatDefinition(string hatId, string animName, string symbolName)
        {
            HatId = hatId;
            AnimName = animName;
            SymbolName = symbolName;
        }
    }

    public static class HatRegistration
    {
        // Cada chapéu novo entra só nesta lista.
        public static readonly HatDefinition[] Hats =
        {
            new HatDefinition("hat_stymulus", "ns_hats_stymulus_kanim", "hat_stymulus"),
            //new HatDefinition("hat_segundo",  "hat_segundo_kanim",  "snapto_hat"),
        };

        public static void RegisterAll()
        {
            foreach (HatDefinition def in Hats)
                RegisterOne(def);
        }

        private static bool RegisterOne(HatDefinition def)
        {
            var slot = Db.Get().AccessorySlots.Hat;
            if (slot.Lookup(def.HatId) != null)
                return true;

            KAnimFile anim = Assets.GetAnim(def.AnimName);
            if (anim == null)
            {
                Debug.LogWarning("[NewSkills] Kanim não encontrado: " + def.AnimName);
                return false;
            }

            KAnim.Build build = anim.GetData().build;
            KAnim.Build.Symbol symbol = null;
            foreach (KAnim.Build.Symbol s in build.symbols)
            {
                if (HashCache.Get().Get(s.hash) == def.SymbolName)
                {
                    symbol = s;
                    break;
                }
            }

            if (symbol == null)
            {
                Debug.LogWarning("[NewSkills] Símbolo '" + def.SymbolName + "' não existe em " + def.AnimName);
                return false;
            }

            var accessory = new Accessory(
                def.HatId,
                Db.Get().Accessories,
                slot,
                anim.batchTag,
                symbol,
                anim,
                null);

            slot.accessories.Add(accessory);
            HashCache.Get().Add(accessory.IdHash.HashValue, accessory.Id);
            return true;
        }
    }
}