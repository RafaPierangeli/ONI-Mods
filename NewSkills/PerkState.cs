using System.Collections.Concurrent;
using UnityEngine;

namespace NewSkills
{
    // v2 — correção de colisão de cache: a chave agora é (Navigator, perkId).
    //
    // Bug da v1: o cache era por Navigator apenas; quando dois perks distintos
    // consultavam o mesmo dupe (ex.: NoSuitSwimPenalty pelos patches de natação
    // e JoyPeaks pelo patch de Overjoyed), o segundo lia a resposta do primeiro.
    // Como os patches de natação rodam constantemente, eles "grudavam" false no
    // cache e venciam qualquer invalidação por evento.
    //
    // Mantém: invalidação dupla (troca de Game + evento de skills), thread-safety
    // (worker threads não gravam no cache), assinatura refeita por Game.
    public static class PerkState
    {
        private static readonly ConcurrentDictionary<(Navigator, string), bool> cache =
            new ConcurrentDictionary<(Navigator, string), bool>();
        private static Game cacheGame;
        private static Game subscribedGame;

        public static bool HasPerk(Navigator navigator, string perkId)
        {
            Game game = Game.Instance;
            if (game == null)
                return false;

            if (!ReferenceEquals(game, cacheGame))
            {
                cache.Clear();
                cacheGame = game;
                subscribedGame = null;
            }

            if (!ReferenceEquals(subscribedGame, game))
            {
                game.Subscribe(-1523247426, OnSkillsChanged);
                subscribedGame = game;
            }

            var key = (navigator, perkId);
            if (cache.TryGetValue(key, out bool has))
                return has;

            // Worker thread sem cache: resposta conservadora, SEM gravar.
            if (!Game.IsOnMainThread())
                return false;

            var perk = Db.Get()?.SkillPerks?.Get(perkId);
            if (perk == null)
            {
                cache[key] = false;
                return false;
            }

            var resume = navigator.GetComponent<MinionResume>();
            has = resume != null && resume.HasPerk(perk);
            cache[key] = has;
            return has;
        }

        private static void OnSkillsChanged(object data)
        {
            cache.Clear();
        }
    }
}