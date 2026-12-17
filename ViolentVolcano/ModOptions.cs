using System;
using Newtonsoft.Json;
using PeterHan.PLib.Options;

namespace ViolentVolcano
{
    [JsonObject]
    [RestartRequired]
    [ConfigFile("config.json", true)]
    public class ModOptions
    {

        [JsonProperty]
        [Option("STRINGS.MODMENU.COMETTILE.TITLE", "STRINGS.MODMENU.COMETTILE.DESC", "STRINGS.MODMENU.CATEGORY.COMETSTITLE")]
        public bool CreateNaturalTiles { get; set; }

        [JsonProperty]
        [Option("STRINGS.MODMENU.COMETMATERIAL.TITLE",
               "STRINGS.MODMENU.COMETMATERIAL.DESC",
               "STRINGS.MODMENU.CATEGORY.COMETSTITLE")]
        public CometTileMaterial TileMaterialChoice { get; set; }

        [JsonProperty]
        [Option("STRINGS.MODMENU.COMETMASS.TITLE",
                "STRINGS.MODMENU.COMETMASS.DESC",
                "STRINGS.MODMENU.CATEGORY.COMETSTITLE")]
        [Limit(10, 200)]
        public int CometMassKg { get; set; }

        [JsonProperty]
        [Option("STRINGS.MODMENU.VIOLENTCHANCE.TITLE",
                "STRINGS.MODMENU.VIOLENTCHANCE.DESC",
                "STRINGS.MODMENU.CATEGORY.VIOLENTERUPTIONTITLE")]
        [Limit(0, 100)]
        public int ViolentChance { get; set; }

        [JsonProperty]
        [Option("STRINGS.MODMENU.VIOLENTMAGMA.TITLE",
                "STRINGS.MODMENU.VIOLENTMAGMA.DESC",
                "STRINGS.MODMENU.CATEGORY.VIOLENTERUPTIONTITLE")]
        [Limit(0, 100)]
        public int MassBonusPercent { get; set; }

        [JsonProperty]
        [Option("STRINGS.MODMENU.COMETNUMBER.TITLE",
                "STRINGS.MODMENU.COMETNUMBER.DESC",
                "STRINGS.MODMENU.CATEGORY.COMETSTITLE")]
        [Limit(1, 6)]
        public int CometCount { get; set; }

        [JsonProperty]
        [Option("STRINGS.MODMENU.COMETDAMAGE.TITLE",
                "STRINGS.MODMENU.COMETDAMAGE.DESC",
                "STRINGS.MODMENU.CATEGORY.COMETSTITLE")]
        [Limit(0, 200)]
        public int DamagePercent { get; set; }

        [JsonProperty]
        [Option("STRINGS.MODMENU.COMETTEMP.TITLE",
                "STRINGS.MODMENU.COMETTEMP.DESC",
                "STRINGS.MODMENU.CATEGORY.COMETSTITLE")]
        [Limit(0, 100)]
        public int TemperatureOffset { get; set; }

        [JsonProperty]
        [Option("STRINGS.MODMENU.VIOLENTGAS.TITLE",
                "STRINGS.MODMENU.VIOLENTGAS.DESC",
                "STRINGS.MODMENU.CATEGORY.VIOLENTERUPTIONTITLE")]
        [Limit(0, 20)]
        public int RockGasPercent { get; set; }

        [JsonProperty]
        [Option("STRINGS.MODMENU.VIOLENTNOTIFICATION.TITLE",
        "STRINGS.MODMENU.VIOLENTNOTIFICATION.DESC",
        "STRINGS.MODMENU.CATEGORY.VIOLENTERUPTIONTITLE")]
        public bool NotifyViolentEruption { get; set; }

        [JsonProperty]
        [Option("STRINGS.MODMENU.SUPPRESSNOTIFICATIONWHENBLOCKED.TITLE",
        "STRINGS.MODMENU.SUPPRESSNOTIFICATIONWHENBLOCKED.DESC",
        "STRINGS.MODMENU.CATEGORY.VIOLENTERUPTIONTITLE")]
        public bool SuppressNotificationWhenBlocked  { get; set; }

        [JsonProperty]
        [Option("STRINGS.MODMENU.COMETSWHENBLOCKED.TITLE",
        "STRINGS.MODMENU.COMETSWHENBLOCKED.DESC",
        "STRINGS.MODMENU.CATEGORY.VIOLENTERUPTIONTITLE")]
        public bool CometsWhenBlocked   { get; set; }

        public ModOptions()
        {
            this.CreateNaturalTiles = true;
            this.TileMaterialChoice = CometTileMaterial.Obsidian;
            this.CometMassKg = 20;
            this.ViolentChance = 50;
            this.MassBonusPercent = 10;
            this.CometCount = 3;
            this.DamagePercent = 100;
            this.TemperatureOffset = 0;
            this.RockGasPercent = 10;
            this.NotifyViolentEruption = true;
            this.SuppressNotificationWhenBlocked = true;
            this.CometsWhenBlocked = false;
        }
    }

    public enum CometTileMaterial
    {
        IgneousRock = 0,
        MaficRock = 1,
        Granite = 2,
        Sandstone = 3,
        Obsidian = 4,
        Diamond = 5,
        Abyssalite = 6
    }

    public static class TileMaterials
    {
        // Usado no CreatePrefab: sem lookup em runtime, seguro na fase de Db.Initialize
        public static SimHashes ToHash(CometTileMaterial choice)
        {
            switch (choice)
            {
                case CometTileMaterial.MaficRock: return SimHashes.MaficRock;
                case CometTileMaterial.Granite: return SimHashes.Granite;
                case CometTileMaterial.Sandstone: return SimHashes.SandStone;
                case CometTileMaterial.Obsidian: return SimHashes.Obsidian;
                case CometTileMaterial.Diamond: return SimHashes.Diamond;
                case CometTileMaterial.Abyssalite: return SimHashes.Katairite;
                default: return SimHashes.IgneousRock;
            }
        }

        // Validação em runtime, quando o ElementLoader já está pronto
        public static SimHashes Resolve(CometTileMaterial choice)
        {
            SimHashes hash = ToHash(choice);
            Element e = ElementLoader.FindElementByHash(hash);

            if (e == null || !e.IsSolid)
            {
                Debug.LogWarning("[ViolentVolcano] Material inválido (" + choice +
                                 "), usando rocha ígnea.");
                return SimHashes.IgneousRock;
            }
            return hash;
        }
    }
}
