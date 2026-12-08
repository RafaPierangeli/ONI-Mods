using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using KSerialization;
using UnityEngine;

namespace StarMapExpanded
{
    /// <summary>Rota de um planeta, ja MATERIALIZADA. Camada 0, imutavel.</summary>
    public sealed class RouteData
    {
        public int Schema;
        public int Pattern;
        public int Direction;
        public int Axis;
        public float Phase;
        public float SecondsPerStep;
        public int BirthIndex;
        public List<AxialI> Cells = new List<AxialI>();

        public AxialI Birth
        {
            get
            {
                if (Cells == null || Cells.Count == 0) return AxialI.INVALID;
                int i = BirthIndex;
                if (i < 0 || i >= Cells.Count) i = 0;
                return Cells[i];
            }
        }

        public bool Valid { get { return Cells != null && Cells.Count >= 3; } }
    }

    /// <summary>
    /// Guarda a rota pronta de cada planeta no save.
    ///
    /// INSTALACAO: o componente e adicionado em SaveGame.OnPrefabInit (ver
    /// SaveGame_RouteDatabase_Patch). Esse e o unico momento em que o serializador
    /// inclui componentes adicionados em runtime. AddOrGet dentro de um tick NAO
    /// entra no save — falha silenciosa, o dado simplesmente nao existe na proxima
    /// carga. Foi o erro que nos custou varias rodadas.
    ///
    /// ARMAZENAMENTO: uma unica string [Serialize]. KSerialization trata string
    /// nativamente; listas e tipos aninhados tem mais superficie para falhar.
    ///
    /// CHAVE = nome do world + ordinal entre mundos do mesmo tipo.
    /// </summary>
    [SerializationConfig(MemberSerialization.OptIn)]
    public sealed class PlanetRouteDatabase : KMonoBehaviour
    {
        [Serialize] private string blob = "";

        private readonly Dictionary<string, string> map = new Dictionary<string, string>();
        private bool parsed;

        private static PlanetRouteDatabase instance;

        /// <summary>Instancia viva. Null se o patch nao instalou ou o save nao carregou.</summary>
        public static PlanetRouteDatabase Get() { return instance; }

        protected override void OnSpawn()
        {
            base.OnSpawn();
            instance = this;
            Parse();
        }

        protected override void OnCleanUp()
        {
            if (instance == this) instance = null;
            base.OnCleanUp();
        }

        // ------------------------------------------------------------------

        public bool TryGet(string key, out RouteData d)
        {
            d = null;
            if (key == null) return false;

            string payload;
            if (!map.TryGetValue(key, out payload)) return false;

            d = Decode(key, payload);
            return d != null && d.Valid;
        }

        public void Set(string key, RouteData d)
        {
            if (key == null || d == null || !d.Valid) return;

            map[key] = Encode(d);
            Flush();
        }

        public void Clear()
        {
            map.Clear();
            Flush();
        }

        public int Count { get { return map.Count; } }

        /// <summary>Uma linha por planeta. Use para comparar sessoes com diff.</summary>
        public string DumpAll()
        {
            StringBuilder sb = new StringBuilder();
            foreach (KeyValuePair<string, string> kv in map)
                sb.Append(kv.Key).Append(" => ").Append(kv.Value).Append('\n');
            return sb.ToString();
        }

        // ------------------------------------------------------------------

        /// <summary>
        /// Serializa: "chave\tpayload\n" por planeta. Tab e newline nao aparecem
        /// em chave nem em payload, entao o split e seguro.
        /// </summary>
        private void Flush()
        {
            StringBuilder sb = new StringBuilder();
            foreach (KeyValuePair<string, string> kv in map)
            {
                sb.Append(kv.Key).Append('\t').Append(kv.Value).Append('\n');
            }
            blob = sb.ToString();
        }

        private void Parse()
        {
            if (parsed) return;
            parsed = true;

            map.Clear();
            if (string.IsNullOrEmpty(blob)) return;

            string[] lines = blob.Split('\n');
            for (int i = 0; i < lines.Length; i++)
            {
                string line = lines[i];
                if (line.Length == 0) continue;

                int tab = line.IndexOf('\t');
                if (tab <= 0 || tab >= line.Length - 1) continue;

                string key = line.Substring(0, tab);
                string payload = line.Substring(tab + 1);
                map[key] = payload;
            }

            if (map.Count > 0)
            {
                Debug.Log(StarMapExpandedMod.LOG_PREFIX
                    + "rotas carregadas do save: " + map.Count);
            }
        }

        // /// <summary>schema;pattern;direction;birthIndex;phase;seconds;r,q;r,q;...</summary>
        // private static string Encode(RouteData d)
        // {
        //     StringBuilder sb = new StringBuilder();
        //     sb.Append(d.Schema).Append(';');
        //     sb.Append(d.Pattern).Append(';');
        //     sb.Append(d.Direction).Append(';');
        //     sb.Append(d.BirthIndex).Append(';');
        //     sb.Append(d.Phase.ToString("R", CultureInfo.InvariantCulture)).Append(';');
        //     sb.Append(d.SecondsPerStep.ToString("R", CultureInfo.InvariantCulture)).Append(';');

        //     for (int i = 0; i < d.Cells.Count; i++)
        //     {
        //         if (i > 0) sb.Append(';');
        //         sb.Append(d.Cells[i].R.ToString(CultureInfo.InvariantCulture));
        //         sb.Append(',');
        //         sb.Append(d.Cells[i].Q.ToString(CultureInfo.InvariantCulture));
        //     }
        //     return sb.ToString();
        // }

        // private static RouteData Decode(string key, string payload)
        // {
        //     if (string.IsNullOrEmpty(payload)) return null;

        //     string[] p = payload.Split(';');
        //     if (p.Length < 7) return null;

        //     RouteData d = new RouteData();
        //     int iv;
        //     float fv;

        //     if (!int.TryParse(p[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out iv)) return null;
        //     d.Schema = iv;
        //     if (!int.TryParse(p[1], NumberStyles.Integer, CultureInfo.InvariantCulture, out iv)) return null;
        //     d.Pattern = iv;
        //     if (!int.TryParse(p[2], NumberStyles.Integer, CultureInfo.InvariantCulture, out iv)) return null;
        //     d.Direction = iv;
        //     if (!int.TryParse(p[3], NumberStyles.Integer, CultureInfo.InvariantCulture, out iv)) return null;
        //     d.BirthIndex = iv;
        //     if (!float.TryParse(p[4], NumberStyles.Float, CultureInfo.InvariantCulture, out fv)) return null;
        //     d.Phase = fv;
        //     if (!float.TryParse(p[5], NumberStyles.Float, CultureInfo.InvariantCulture, out fv)) return null;
        //     d.SecondsPerStep = fv;

        //     d.Cells = new List<AxialI>(p.Length - 6);

        //     for (int i = 6; i < p.Length; i++)
        //     {
        //         string[] pq = p[i].Split(',');
        //         if (pq.Length != 2) return null;

        //         int r, q;
        //         if (!int.TryParse(pq[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out r)) return null;
        //         if (!int.TryParse(pq[1], NumberStyles.Integer, CultureInfo.InvariantCulture, out q)) return null;

        //         AxialI a = new AxialI();
        //         a.r = r;
        //         a.q = q;
        //         d.Cells.Add(a);
        //     }

        //     return d;
        // }
                /// <summary>schema;pattern;direction;birthIndex;axis;phase;seconds;r,q;r,q;...</summary>
        private static string Encode(RouteData d)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append(d.Schema).Append(';');
            sb.Append(d.Pattern).Append(';');
            sb.Append(d.Direction).Append(';');
            sb.Append(d.BirthIndex).Append(';');
            sb.Append(d.Axis).Append(';');
            sb.Append(d.Phase.ToString("R", CultureInfo.InvariantCulture)).Append(';');
            sb.Append(d.SecondsPerStep.ToString("R", CultureInfo.InvariantCulture)).Append(';');

            for (int i = 0; i < d.Cells.Count; i++)
            {
                if (i > 0) sb.Append(';');
                sb.Append(d.Cells[i].R.ToString(CultureInfo.InvariantCulture));
                sb.Append(',');
                sb.Append(d.Cells[i].Q.ToString(CultureInfo.InvariantCulture));
            }
            return sb.ToString();
        }

        private static RouteData Decode(string key, string payload)
        {
            if (string.IsNullOrEmpty(payload)) return null;

            string[] p = payload.Split(';');
            if (p.Length < 8) return null;

            RouteData d = new RouteData();
            int iv;
            float fv;

            if (!int.TryParse(p[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out iv)) return null;
            d.Schema = iv;
            if (!int.TryParse(p[1], NumberStyles.Integer, CultureInfo.InvariantCulture, out iv)) return null;
            d.Pattern = iv;
            if (!int.TryParse(p[2], NumberStyles.Integer, CultureInfo.InvariantCulture, out iv)) return null;
            d.Direction = iv;
            if (!int.TryParse(p[3], NumberStyles.Integer, CultureInfo.InvariantCulture, out iv)) return null;
            d.BirthIndex = iv;
            if (!int.TryParse(p[4], NumberStyles.Integer, CultureInfo.InvariantCulture, out iv)) return null;
            d.Axis = iv;
            if (!float.TryParse(p[5], NumberStyles.Float, CultureInfo.InvariantCulture, out fv)) return null;
            d.Phase = fv;
            if (!float.TryParse(p[6], NumberStyles.Float, CultureInfo.InvariantCulture, out fv)) return null;
            d.SecondsPerStep = fv;

            d.Cells = new List<AxialI>(p.Length - 7);

            for (int i = 7; i < p.Length; i++)
            {
                string[] pq = p[i].Split(',');
                if (pq.Length != 2) return null;

                int r, q;
                if (!int.TryParse(pq[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out r)) return null;
                if (!int.TryParse(pq[1], NumberStyles.Integer, CultureInfo.InvariantCulture, out q)) return null;

                AxialI a = new AxialI();
                a.r = r;
                a.q = q;
                d.Cells.Add(a);
            }

            return d;
        }
    }
}