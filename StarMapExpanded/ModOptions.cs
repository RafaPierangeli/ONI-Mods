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
                        "Orbita",Format = "F0")]
                [Limit(60, 1800, 1f)]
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
                        "Planetas",Format = "F0")]
                [Limit(10, 7200, 1f)]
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
                        "Debug", Format = "F0")]
                [Limit(0, 6000, 1f)]
                public float DebugImpactorEta { get; set; }

                [JsonProperty]
                [Option("Notify idle rockets",
                        "Mostra um aviso quando um foguete para em órbita sem destino definido. " +
                        "Clicar no aviso abre o mapa estelar no foguete.",
                        "Notifications")]
                public bool NotifyIdleRockets { get; set; }

                [JsonProperty]
                [Option("Idle notification delay (s)",
                        "Quanto tempo o foguete precisa ficar parado antes do aviso. " +
                        "Evita avisar durante manobras curtas.",
                        "Notifications",Format = "F0")]
                [Limit(4f, 120f, 1f)]
                public float IdleNotifySeconds { get; set; }

                [JsonProperty]
                [Option("Notify planet movement",
                "Shows a notification each time a planet advances one cell on the star map. " +
                "Clicking it opens the star map on that planet.",
                "Notifications")]
                public bool NotifyPlanetMoved { get; set; }

                [JsonProperty]
                [Option("Notify planet orbit rotation",
                        "Shows a notification each time a rocket orbit around a planet advances one " +
                        "cell. Clicking it opens the star map on that planet.",
                        "Notifications")]
                public bool NotifyOrbitRotated { get; set; }

                [JsonProperty]
                [Option("Planet notification cooldown (s)",
                        "Minimum seconds between two notifications of the same type for the same " +
                        "planet. 0 = notify every event.",
                        "Notifications", Format = "F0")]
                [Limit(0f, 300f, 1f)]
                public float PlanetNotifyCooldownSeconds { get; set; }

                [JsonProperty]
                [Option("Notify incoming meteor showers",
                "Shows an alert when a meteor shower is on its way to a planet and is " +
                "about to arrive. Clicking it opens the star map on that planet.",
                "Notifications")]
                public bool NotifyMeteorShowers { get; set; }

                [JsonProperty]
                [Option("Meteor alert lead time (s)",
                        "How many seconds before impact the alert appears.",
                        "Notifications", Format = "F0")]
                [Limit(10f, 600f, 1f)]
                public float MeteorAlertSeconds { get; set; }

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

                // ---------------- POIs e mineração ----------------

                [JsonProperty]
                [Option("Campos de mineracao finitos",
                        "Ligado: nenhum campo de mineracao se reabastece. A capacidade so cai. " +
                        "Desligado: comportamento do jogo. Campos gerados por meteoros sao SEMPRE " +
                        "finitos, com ou sem esta opcao.",
                        "POIs")]
                public bool FinitePOIs { get; set; }

                [JsonProperty]
                [Option("Campos de meteoro somem ao esgotar",
                        "Ligado: quando um campo gerado por meteoro chega a zero, ele desaparece do " +
                        "mapa. Desligado: fica na celula, vazio e mineravel. Campos naturais do mapa " +
                        "NUNCA sao removidos.",
                        "POIs")]
                public bool RemoveExhaustedFields { get; set; }

                [JsonProperty]
                [Option("Meteoros geram campo ao serem abatidos",
                        "Ligado: um meteoro destruido no espaco deixa detritos mineraveis na celula " +
                        "onde morreu. Desligado: nada e gerado.",
                        "POIs")]
                public bool SpawnMiningFieldOnKill { get; set; }

                [JsonProperty]
                [Option("Chance de gerar campo (%)",
                        "Probabilidade de um meteoro abatido deixar campo. 100 = sempre, 0 = nunca. " +
                        "O sorteio acontece no momento do abate.",
                        "POIs", Format = "F0")]
                [Limit(0f, 100f, 1f)]
                public float SpawnChancePercent { get; set; }

                [JsonProperty]
                [Option("Capacidade do campo (toneladas)",
                        "Massa total escavavel do campo gerado. Campos naturais do jogo tem 30 a 90 t; " +
                        "aqui o padrao e menor de proposito: e recompensa, nao jackpot. Tambem zera os " +
                        "recursos bonus que o prefab traria.",
                        "POIs", Format = "F0")]
                [Limit(0.5f, 50f, 1f)]
                public float MeteorFieldCapacityTons { get; set; }

                [JsonProperty]
                [Option("Notificar novo campo de mineracao",
                        "Mostra um aviso quando um meteoro abatido gera campo. Clicar abre o mapa " +
                        "estelar no campo.",
                        "Notifications")]
                public bool NotifyNewMiningField { get; set; }

                [JsonProperty]
                [Option("Prefab forcado do campo",
                        "Id do prefab usado em TODOS os campos de meteoro, ignorando a tabela por tipo " +
                        "de meteoro. Deixe vazio para usar a tabela.",
                        "Debug")]
                public string MeteorFieldPrefabId { get; set; }

                [JsonProperty]
                [Option("Foguete minerando não segue a órbita",
                        "Ligado: um foguete parado em cima de um campo de mineração não é arrastado " +
                        "pelo movimento do planeta nem pelo giro do anel. Desligado: acompanha o " +
                        "planeta mesmo minerando.",
                        "Orbita")]
                public bool IgnoreOrbitWhileMining { get; set; }

                // ---------------- Mini demolidor ----------------
                [JsonProperty]
                [Option("Mini demolidores",
                        "Ligado: pequenos impactores aparecem de tempos em tempos e caem num " +
                        "planeta ja revelado. Podem ser abatidos com misseis de longo alcance; se " +
                        "cair, abre uma cratera. Desligado: nenhum aparece.",
                        "Mini Demolidor")]
                public bool EnableMiniDemolior { get; set; }

                [JsonProperty]
                [Option("Chance por ciclo (%)",
                        "Probabilidade de tentar um lancamento a cada ciclo. 1 = cerca de um a cada " +
                        "100 ciclos. 0 = desligado. O sorteio e feito uma vez por ciclo, nunca por segundo.",
                        "Mini Demolidor", Format = "F0")]
                [Limit(0f, 100f, 1f)]
                public float MiniDemoliorChancePercent { get; set; }

                [JsonProperty]
                [Option("Maximo simultaneos",
                        "Quantos mini demolidores podem estar em voo ao mesmo tempo. Se um " +
                        "demolidor do jogo estiver em voo, nenhum novo e lancado ate ele terminar.",
                        "Mini Demolidor")]
                [Limit(1, 5)]
                public int MiniDemoliorMaxSimultaneous { get; set; }

                [JsonProperty]
                [Option("Carencia inicial (ciclos)",
                        "Ciclos antes do primeiro mini demolidor poder aparecer. Se o mapa tiver um " +
                        "demolidor do jogo, a carencia so conta depois de derrota-lo. 0 = pode vir desde " +
                        "o primeiro ciclo.",
                        "Mini Demolidor")]
                [Limit(0, 100)]
                public int MiniDemoliorGraceCycles { get; set; }

                [JsonProperty]
                [Option("Raio de impacto (celulas)",
                        "Raio da cratera. 5 = dano localizado; 25 = devasta uma regiao inteira. " +
                        "O impacto nunca atinge o nucleo do planeta.",
                        "Mini Demolidor")]
                [Limit(5, 25)]
                public int MiniDemoliorImpactRadius { get; set; }

                [JsonProperty]
                [Option("Temperatura minima da cratera (C)",
                "Piso da temperatura do material gerado. Valores altos podem virar magma e " +
                "escapar do controle. Cada impacto sorteia um valor entre o minimo e o maximo.",
                "Mini Demolidor", Format = "F2")]
                [Limit(-50f, 1000f)]
                public float MiniDemoliorImpactTempMinC { get; set; }

                [JsonProperty]
                [Option("Temperatura maxima da cratera (C)",
                        "Teto da temperatura do material gerado.",
                        "Mini Demolidor", Format = "F2")]
                [Limit(500f, 2500f)]
                public float MiniDemoliorImpactTempMaxC { get; set; }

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

                        FinitePOIs = false;
                        RemoveExhaustedFields = true;
                        SpawnMiningFieldOnKill = true;
                        SpawnChancePercent = 50f;
                        MeteorFieldCapacityTons = 8f;
                        NotifyNewMiningField = true;
                        MeteorFieldPrefabId = "";
                        IgnoreOrbitWhileMining = false;

                        EnableMiniDemolior = true;
                        MiniDemoliorChancePercent = 1f;
                        MiniDemoliorMaxSimultaneous = 2;
                        MiniDemoliorGraceCycles = 100;
                        MiniDemoliorImpactRadius = 10;
                        MiniDemoliorImpactTempMinC = 150f;
                        MiniDemoliorImpactTempMaxC = 2000f;

                        DebugImpactorEta = 0f;

                        NotifyIdleRockets = true;
                        IdleNotifySeconds = 10f;
                        NotifyPlanetMoved = true;
                        NotifyOrbitRotated = true;
                        PlanetNotifyCooldownSeconds = 0f;
                        NotifyMeteorShowers = true;
                        MeteorAlertSeconds = 300f;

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