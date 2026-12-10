using System.Collections.Generic;
using Newtonsoft.Json;
using PeterHan.PLib.Options;

namespace StarMapExpanded
{
    public enum OrbitDirection
    {
        Clockwise = 0,
        CounterClockwise = 1
    }

    [JsonObject]
    [ConfigFile("config.json", true)]
    public class ModOptions
    {
        // ---------------- Foguetes ----------------

        [JsonProperty]
        [Option("Orbita dos foguetes",
                "Ligado: o foguete parado no anel de um planeta gira em volta dele.",
                "Orbita")]
        public bool EnableOrbit { get; set; }

        [JsonProperty]
        [Option("Usar a mesma velocidade para todos",
                "Ligado: todos os planetas usam a velocidade abaixo. Desligado: cada planeta " +
                "recebe uma velocidade propria, sempre a mesma em qualquer save.",
                "Orbita")]
        public bool UseUniformSpeed { get; set; }

        [JsonProperty]
        [Option("Segundos por volta",
                "Tempo para o foguete dar uma volta completa no anel (6 celulas). " +
                "So vale quando 'Usar a mesma velocidade' esta ligado.",
                "Orbita")]
        [Limit(60, 1800)]
        public float UniformSecondsPerOrbit { get; set; }

        [JsonProperty]
        [Option("Usar o mesmo sentido para todos",
                "Ligado: todos giram no sentido abaixo. Desligado: cada planeta recebe um " +
                "sentido proprio, sempre o mesmo em qualquer save.",
                "Orbita")]
        public bool UseUniformDirection { get; set; }

        [JsonProperty]
        [Option("Sentido do giro",
                "So vale quando 'Usar o mesmo sentido' esta ligado.",
                "Orbita")]
        public OrbitDirection UniformDirection { get; set; }

        // ---------------- Planetas ----------------

        [JsonProperty]
        [Option("Planetas em movimento",
                "Ligado: os planetas se deslocam lentamente pelo mapa estelar, levando " +
                "consigo os foguetes em orbita. Desligado: planetas ficam parados.",
                "Planetas")]
        public bool EnablePlanetMotion { get; set; }

        [JsonProperty]
        [Option("Mesma velocidade para todos os planetas",
                "Ligado: todos usam 'Segundos por passo do planeta'. Desligado: cada planeta " +
                "recebe um tempo proprio, sempre o mesmo em qualquer save.",
                "Planetas")]
        public bool PlanetUseUniformSpeed { get; set; }

        [JsonProperty]
        [Option("Segundos por passo do planeta",
                "Intervalo entre cada celula que o planeta anda. 1800 = 3 ciclos. " +
                "So vale quando 'Mesma velocidade para todos os planetas' esta ligado.",
                "Planetas")]
        [Limit(10, 7200)]
        public int PlanetStepSeconds { get; set; }

        [JsonProperty]
        [Option("Todos os planetas no mesmo sentido",
                "Ligado: todos percorrem o trajeto no sentido abaixo, o que reduz conflitos " +
                "entre orbitas vizinhas. Desligado: cada planeta recebe um sentido proprio.",
                "Planetas")]
        public bool PlanetUseUniformDirection { get; set; }

        [JsonProperty]
        [Option("Sentido dos planetas",
                "So vale quando 'Todos os planetas no mesmo sentido' esta ligado.",
                "Planetas")]
        public OrbitDirection PlanetUniformDirection { get; set; }

        // ---------------- Debug ----------------

        [JsonProperty]
        [Option("Debug: ETA do demolidor (s)",
                "Somente para teste. Maior que 0 aplica esta ETA ao demolidor em voo no " +
                "proximo segundo. Mude o valor para disparar de novo. 0 = desligado.",
                "Debug")]
        [Limit(0, 6000)]
        public float DebugImpactorEta { get; set; }

        // ---------------- Avancado (nao aparece no menu) ----------------

        /// <summary>
        /// Override por planeta, chaveado pelo nome curto do worldName
        /// (ex.: "VanillaSandstoneDefault"). Valores 0 ou -1 = automatico.
        /// </summary>
        [JsonProperty]
        public Dictionary<string, PlanetOrbitOverride> PlanetOverrides { get; set; }

        /// <summary>Override do MOVIMENTO do planeta. Pattern: 0 = vai e volta, 1 = anel.</summary>
        [JsonProperty]
        public Dictionary<string, PlanetMotionOverride> PlanetMotions { get; set; }

        [JsonProperty]
        public bool ForceRerollRoutes { get; set; }


        public ModOptions()
        {
            EnableOrbit = true;
            UseUniformSpeed = false;
            UniformSecondsPerOrbit = 300f;
            UseUniformDirection = false;
            UniformDirection = OrbitDirection.Clockwise;

            EnablePlanetMotion = true;
            PlanetUseUniformSpeed = false;
            PlanetStepSeconds = 1800;
            PlanetUseUniformDirection = false;
            PlanetUniformDirection = OrbitDirection.Clockwise;
            DebugImpactorEta = 0f;

            PlanetOverrides = new Dictionary<string, PlanetOrbitOverride>();
            PlanetMotions = new Dictionary<string, PlanetMotionOverride>();
            ForceRerollRoutes = false;
            
        }
    }

    [JsonObject]
    public class PlanetOrbitOverride
    {
        [JsonProperty] public float SecondsPerOrbit { get; set; }
        [JsonProperty] public int Direction { get; set; }
    }

        [JsonObject]
    public class PlanetMotionOverride
    {
        // Sentinela de "automatico": cada campo e opcional e independente.
        // Apagar a entrada do dicionario (ou zerar tudo) volta ao padrao.

        /// <summary>Segundos por passo. 0 = automatico.</summary>
        [JsonProperty] public float SecondsPerStep { get; set; }

        /// <summary>1 = horario, -1 = anti-horario, 0 = automatico.</summary>
        [JsonProperty] public int Direction { get; set; }

        /// <summary>0 = vai e volta, 1 = anel, -1 = automatico.</summary>
        [JsonProperty] public int Pattern { get; set; } = -1;

        /// <summary>0..5 forca o eixo/inicio. -1 = automatico.</summary>
        [JsonProperty] public int Axis { get; set; } = -1;

        /// <summary>0..1 forca a defasagem. -1 = automatico.</summary>
        [JsonProperty] public float Phase { get; set; } = -1f;
    }
}