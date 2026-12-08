using System;
using Newtonsoft.Json;
using PeterHan.PLib.Options;

namespace EnergyBuildings
{
    [JsonObject]
    [RestartRequired]
	[ConfigFile("config.json", true)]
    public class EnergyBuildingsOptions : SingletonOptions<EnergyBuildingsOptions>
    {

        [Option("STRINGS.MENUCONFIGS.ENABLEBUILDINGS.LARGEBATTERY_TITLE", null, "Enable Buildings")]
[JsonProperty]
public bool EnableLargeBattery { get; set; } = true;

[Option("STRINGS.MENUCONFIGS.ENABLEBUILDINGS.LARGESMARTBATTERY_TITLE", null, "Enable Buildings")]
[JsonProperty]
public bool EnableLargeSmartBattery { get; set; } = true;

[Option("STRINGS.MENUCONFIGS.ENABLEBUILDINGS.SUPERHIGHWATTAGEWIRE_TITLE", null, "Enable Buildings")]
[JsonProperty]
public bool EnableSuperHighWattageWire { get; set; } = true;

[Option("STRINGS.MENUCONFIGS.ENABLEBUILDINGS.SUPERHIGHWATTAGEWIREBRIDGE_TITLE", null, "Enable Buildings")]
[JsonProperty]
public bool EnableSuperHighWattageWireBridge { get; set; } = true;

[Option("STRINGS.MENUCONFIGS.ENABLEBUILDINGS.POWERSENSOR_TITLE", null, "Enable Buildings")]
[JsonProperty]
public bool EnablePowerSensor { get; set; } = true;

[Option("STRINGS.MENUCONFIGS.ENABLEBUILDINGS.MICROTRANSFORMER_TITLE", null, "Enable Buildings")]
[JsonProperty]
public bool EnableMicroTransformer { get; set; } = true;

[Option("STRINGS.MENUCONFIGS.ENABLEBUILDINGS.LIQUIDSCRUBBER_TITLE", null, "Enable Buildings")]
[JsonProperty]
public bool EnableLiquidScrubber { get; set; } = true;

[Option("STRINGS.MENUCONFIGS.ENABLEBUILDINGS.RIBBEDFIREPOLE_TITLE", null, "Enable Buildings")]
[JsonProperty]
public bool EnableRibbedFirePole { get; set; } = true;

[Option("STRINGS.MENUCONFIGS.ENABLEBUILDINGS.LAVALAMP_TITLE", null, "Enable Buildings")]
[JsonProperty]
public bool EnableLavaLamp { get; set; } = true;

[Option("STRINGS.MENUCONFIGS.ENABLEBUILDINGS.SALTLAMP_TITLE", null, "Enable Buildings")]
[JsonProperty]
public bool EnableSaltLamp { get; set; } = true;

[Option("STRINGS.MENUCONFIGS.ENABLEBUILDINGS.WALLLAMP_TITLE", null, "Enable Buildings")]
[JsonProperty]
public bool EnableWallLamp { get; set; } = true;

[Option("STRINGS.MENUCONFIGS.ENABLEBUILDINGS.CEILINGLAMP_TITLE", null, "Enable Buildings")]
[JsonProperty]
public bool EnableCeilingLamp { get; set; } = true;
        
        [Option("STRINGS.MENUCONFIGS.LARGESMARTBATTERY.STEEL_TITLE", "STRINGS.MENUCONFIGS.LARGESMARTBATTERY.STEEL_TOOLTIP", "Large Smart Battery")]
        [Limit(200, 2500, 1)]
        [JsonProperty]
        public int SteelMassKg { get; set; } = 1200;

		[Option("STRINGS.MENUCONFIGS.LARGESMARTBATTERY.PLASTIC_TITLE","STRINGS.MENUCONFIGS.LARGESMARTBATTERY.PLASTIC_TOOLTIP", "Large Smart Battery")]
        [Limit(100, 2500, 1)]
        [JsonProperty]
        public int PlasticMassKg { get; set; } = 300;

		[Option("STRINGS.MENUCONFIGS.LARGESMARTBATTERY.GLASS_TITLE",
                "STRINGS.MENUCONFIGS.LARGESMARTBATTERY.GLASS_TOOLTIP", "Large Smart Battery")]
        [Limit(100, 2500, 1)]
        [JsonProperty]
        public float GlassMassKg { get; set; } = 200f;

        [Option("STRINGS.MENUCONFIGS.LARGESMARTBATTERY.JOULESCAPACITY_TITLE",
                "STRINGS.MENUCONFIGS.LARGESMARTBATTERY.JOULESCAPACITY_TOOLTIP", "Large Smart Battery")]
        [Limit(1000, 500000, 1000)]
        [JsonProperty]
        public float JoulesCapacity { get; set; } = 200000f;

		[Option("STRINGS.MENUCONFIGS.LARGESMARTBATTERY.JOULES_TITLE",
                "STRINGS.MENUCONFIGS.LARGESMARTBATTERY.JOULES_TOOLTIP", "Large Smart Battery")]
        [Limit(0, 3, 0.1)]
        [JsonProperty]
        public float JoulesLostPerSecond { get; set; } = 0.5f;

		[Option("STRINGS.MENUCONFIGS.LARGESMARTBATTERY.SELFHEAT_TITLE",
                "STRINGS.MENUCONFIGS.LARGESMARTBATTERY.SELFHEAT_TOOLTIP", "Large Smart Battery")]
        [Limit(0, 5, 0.1)]
        [JsonProperty]
        public float SelfHeatKilowatts { get; set; } = 0.5f;

        [Option("STRINGS.MENUCONFIGS.LARGEBATTERY.STEEL_TITLE", "STRINGS.MENUCONFIGS.LARGEBATTERY.STEEL_TOOLTIP", LargeBatteryConfig.Id)]
        [Limit(200, 2500, 1)]
        [JsonProperty]
        public int LBMassKg { get; set; } = 800;

        [Option("STRINGS.MENUCONFIGS.LARGEBATTERY.JOULESCAPACITY_TITLE",
                "STRINGS.MENUCONFIGS.LARGEBATTERY.JOULESCAPACITY_TOOLTIP", LargeBatteryConfig.Id)]
        [Limit(1000, 200000, 1000)]
        [JsonProperty]
        public float LBJoulesCapacity { get; set; } = 80000f;

		[Option("STRINGS.MENUCONFIGS.LARGEBATTERY.JOULES_TITLE",
                "STRINGS.MENUCONFIGS.LARGEBATTERY.JOULES_TOOLTIP", LargeBatteryConfig.Id)]
        [Limit(0, 3, 0.05)]
        [JsonProperty]
        public float LBJoulesLostPerSecond { get; set; } = 0.6666667f;

		[Option("STRINGS.MENUCONFIGS.LARGEBATTERY.SELFHEAT_TITLE",
                "STRINGS.MENUCONFIGS.LARGEBATTERY.SELFHEAT_TOOLTIP", LargeBatteryConfig.Id)]
        [Limit(0, 5, 0.05)]
        [JsonProperty]
        public float LBSelfHeatKilowatts { get; set; } = 1.35f;

        [Option("STRINGS.MENUCONFIGS.SUPERHIGHWATTAGEWIRE.CERAMIC_TITLE", "STRINGS.MENUCONFIGS.SUPERHIGHWATTAGEWIRE.CERAMIC_TOOLTIP", SuperHighWattageWireConfig.ID)]
        [Limit(100, 500, 1)]
        [JsonProperty]
        public int CeramicMassKg { get; set; } = 200;

		[Option("STRINGS.MENUCONFIGS.SUPERHIGHWATTAGEWIRE.PLASTIC_TITLE","STRINGS.MENUCONFIGS.SUPERHIGHWATTAGEWIRE.PLASTIC_TOOLTIP", SuperHighWattageWireConfig.ID)]
        [Limit(100, 500, 1)]
        [JsonProperty]
        public int WirePlasticMassKg { get; set; } = 100;

        [Option("STRINGS.MENUCONFIGS.SUPERHIGHWATTAGEWIRE.HIGHCONDUCTOR_TITLE",
                "STRINGS.MENUCONFIGS.SUPERHIGHWATTAGEWIRE.HIGHCONDUCTOR_TOOLTIP", SuperHighWattageWireConfig.ID)]
        [Limit(100, 500, 1)]
        [JsonProperty]
        public int HighCondutorMassKg { get; set; } = 100;

		[Option("STRINGS.MENUCONFIGS.SUPERHIGHWATTAGEWIRE.WATTSCAPACITY_TITLE",
                "STRINGS.MENUCONFIGS.SUPERHIGHWATTAGEWIRE.WATTSCAPACITY_TOOLTIP", SuperHighWattageWireConfig.ID)]
        [Limit(10, 500, 1)]
        [JsonProperty]
        public float WattsCapacity { get; set; } = 100f;


		[Option("STRINGS.MENUCONFIGS.LIQUIDSCRUBBER.GERMS_TITLE", "STRINGS.MENUCONFIGS.LIQUIDSCRUBBER.GERMS_TOOLTIP", "Liquid Germs Scrubber")]
		[Limit(100.0, 1000000.0, 1000)]
		public int GermsPerKg { get; set; } = 10000;

		[Option("Max KG/s", "The maximum rate Bleach Stone can be consumed", "Liquid Germs Scrubber")]
		[Limit(0.0, 1.0, 0.05)]
		public float MaxKgPerSec { get; set; } = 0.25f;

        [Option("STRINGS.MENUCONFIGS.TRAVELTUBE.WAXBOOST_TITLE",
        "STRINGS.MENUCONFIGS.TRAVELTUBE.WAXBOOST_TOOLTIP", "Travel Tube")]
        [Limit(0.25, 3.0, 0.05)]
        [JsonProperty]
        public float WaxSpeedBoostMultiplier { get; set; } = 0.25f;

        internal static EnergyBuildingsBalanceProfile CurrentProfile
        {
            get
            {
                var config = ConfigsClass.Configs ?? new EnergyBuildingsOptions();
                return new EnergyBuildingsBalanceProfile(
                    (float)config.SteelMassKg, (float)config.PlasticMassKg, (float)config.GlassMassKg, config.JoulesCapacity, config.JoulesLostPerSecond, config.SelfHeatKilowatts);
            }
        }

        internal static LargeBatteryBalanceProfile LBCurrentProfile
        {
            get
            {
                var config = ConfigsClass.Configs ?? new EnergyBuildingsOptions();
                return new LargeBatteryBalanceProfile(
                    (float)config.LBMassKg, config.LBJoulesCapacity, config.LBJoulesLostPerSecond, config.LBSelfHeatKilowatts);
            }
        }

        internal static SuperHighWattageHireBalanceProfile WireCurrentProfile
        {
            get
            {
                var config = ConfigsClass.Configs ?? new EnergyBuildingsOptions();
                return new SuperHighWattageHireBalanceProfile(
                    (float)config.CeramicMassKg, (float)config.WirePlasticMassKg, (float)config.HighCondutorMassKg, config.WattsCapacity);
            }
        }
    }

    public static class ConfigsClass
    {
        public static EnergyBuildingsOptions Configs { get; set; }

        public static void ReadSettings()
        {
            Configs = POptions.ReadSettings<EnergyBuildingsOptions>();
            if (Configs == null)
            {
                Configs = new EnergyBuildingsOptions();
            }
        }
    }
}