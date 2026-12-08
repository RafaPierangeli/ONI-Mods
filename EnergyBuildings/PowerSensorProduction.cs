using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using KSerialization;
using STRINGS;
using UnityEngine;

namespace EnergyBuildings
{
    [SerializationConfig(MemberSerialization.OptIn)]
    internal class PowerSensorProduction : Switch, ISaveLoadable, IThresholdSwitch, ISim200ms
    {

// private static readonly Type radiationGeneratorType =
//     AccessTools.TypeByName("RadiationGenerator.RadiationPowerGenerator");
// private static readonly PropertyInfo radiationWattageProp =
//     radiationGeneratorType != null
//         ? AccessTools.Property(radiationGeneratorType, "CurrentWattage")
//         : null;

//         private static readonly Type shinebugJarType =
//     AccessTools.TypeByName("ShinebugJar.ShinebugJar");
// private static readonly PropertyInfo shinebugJarWattageProp =
//     shinebugJarType != null
//         ? AccessTools.Property(shinebugJarType, "CurrentWattage")
//         : null;


        public int PowerCell { get; private set; }

        public float CurrentValue
        {
            get
            {
                return (float)this._powerGenerated;
            }
        }

        public LocString Title
        {
            get
            {
                return STRINGS.BUILDINGS.PREFABS.POWERSENSORPRODUCTION.NAME;
            }
        }

        public LocString ThresholdValueName
        {
            get
            {
                return UI.OVERLAYS.POWER.WATTS_GENERATED;
            }
        }

        public LocString ThresholdValueUnits()
        {
            return UI.UNITSUFFIXES.ELECTRICAL.WATT;
        }

        public string AboveToolTip
        {
            get
            {
                return STRINGS.BUILDINGS.PREFABS.POWERSENSORPRODUCTION.ABOVE;
            }
        }

        public string BelowToolTip
        {
            get
            {
                return STRINGS.BUILDINGS.PREFABS.POWERSENSORPRODUCTION.BELOW;
            }
        }

        public ThresholdScreenLayoutType LayoutType
        {
            get
            {
                return ThresholdScreenLayoutType.SliderBar;
            }
        }

        public int IncrementScale
        {
            get
            {
                return 1;
            }
        }

        public float RangeMin
        {
            get
            {
                return 0f;
            }
        }

        public float RangeMax
        {
            get
            {
                return 100000f;
            }
        }

        public float GetRangeMinInputField()
        {
            return 0f;
        }

        public float GetRangeMaxInputField()
        {
            return 100000f;
        }

        public NonLinearSlider.Range[] GetRanges
        {
            get
            {
                return new NonLinearSlider.Range[]
                {
                    new NonLinearSlider.Range(5f, 5f),
                    new NonLinearSlider.Range(35f, 1000f),
                    new NonLinearSlider.Range(50f, 3000f),
                    new NonLinearSlider.Range(10f, this.RangeMax)
                };
            }
        }

        public bool IsConnected
        {
            get
            {
                return Grid.Objects[this.PowerCell, 26] != null;
            }
        }

        public float Threshold
        {
            get
            {
                return this._threshold;
            }
            set
            {
                this._threshold = value;
            }
        }

        public bool ActivateAboveThreshold
        {
            get
            {
                return this._activateAboveThreshold;
            }
            set
            {
                this._activateAboveThreshold = value;
            }
        }

        protected override void OnPrefabInit()
        {
            base.OnPrefabInit();
            
            PowerSensorProduction.PowerSensorStatus = new StatusItem("POWERSENSORPRODUCTION_STATUS", "BUILDINGS", "", StatusItem.IconType.Info, NotificationType.Neutral, false, OverlayModes.Power.ID, true, 129022, null);
            PowerSensorProduction.PowerSensorStatus.SetResolveStringCallback(new Func<string, object, string>(this.ResolveStringCallback));
        }

        protected override void OnSpawn()
        {
            base.OnSpawn();
            this.PowerCell = Grid.PosToCell(this);
            this.switchedOn = false;
            base.OnToggle += this.OnSwitchToggled;
            this.UpdateLogicCircuit();
            this.UpdateVisualState(true);
            this._wasOn = base.IsSwitchedOn;
            this.statusGUID = base.GetComponent<KSelectable>().AddStatusItem(PowerSensorProduction.PowerSensorStatus, this);
            OverlayScreen instance = OverlayScreen.Instance;
            instance.OnOverlayChanged = (Action<HashedString>)Delegate.Combine(instance.OnOverlayChanged, new Action<HashedString>(this.OverlayChanged));
        }

        protected override void OnCleanUp()
        {
            base.OnCleanUp();
            base.GetComponent<KSelectable>().RemoveStatusItem(this.statusGUID, false);
            OverlayScreen instance = OverlayScreen.Instance;
            instance.OnOverlayChanged = (Action<HashedString>)Delegate.Remove(instance.OnOverlayChanged, new Action<HashedString>(this.OverlayChanged));
        }

        private void OverlayChanged(HashedString hash)
        {
            if (hash == OverlayModes.None.ID || hash == OverlayModes.Power.ID || hash == OverlayModes.Logic.ID)
            {
                this.UpdateVisualState(false);
            }
        }

        private float GetWattsGeneratedByCircuit(ushort circuitID)
        {
            return Game.Instance.circuitManager.GetWattsGeneratedByCircuit(circuitID);
        }

        private static readonly Dictionary<Type, PropertyInfo> wattagePropertyCache =
    new Dictionary<Type, PropertyInfo>();

private static PropertyInfo GetWattageProperty(Type type)
{
    PropertyInfo prop;
    if (wattagePropertyCache.TryGetValue(type, out prop))
    {
        return prop;
    }
    prop = AccessTools.Property(type, "CurrentWattage");
    wattagePropertyCache[type] = prop;
    return prop;
}

private float GetActualWattsGeneratedByCircuit(ushort circuitID)
{
    float num = 0f;
    List<Generator> generatorsOnCircuit = Game.Instance.circuitManager.GetGeneratorsOnCircuit(circuitID);
    if (generatorsOnCircuit == null)
    {
        return 0f;
    }
    foreach (Generator generator in generatorsOnCircuit)
    {
        if (generator == null)
        {
            continue;
        }
        SteamTurbine steamTurbine = generator as SteamTurbine;
        if (steamTurbine != null)
        {
            num += steamTurbine.CurrentWattage;
            continue;
        }
        SolarPanel solarPanel = generator as SolarPanel;
        if (solarPanel != null)
        {
            num += solarPanel.CurrentWattage;
            continue;
        }
        PropertyInfo wattageProp = GetWattageProperty(generator.GetType());
        if (wattageProp != null)
        {
            try
            {
                num += (float)wattageProp.GetValue(generator, null);
            }
            catch
            {
                num += generator.IsProducingPower() ? generator.WattageRating : 0f;
            }
            continue;
        }
        num += generator.IsProducingPower() ? generator.WattageRating : 0f;
    }
    return num;
}

//         private float GetActualWattsGeneratedByCircuit(ushort circuitID)
// {
//     float num = 0f;
//     List<Generator> generatorsOnCircuit = Game.Instance.circuitManager.GetGeneratorsOnCircuit(circuitID);
//     if (generatorsOnCircuit == null)
//     {
//         return 0f;
//     }
//     foreach (Generator generator in generatorsOnCircuit)
//     {
//         if (generator == null)
//         {
//             continue;
//         }
//         SteamTurbine steamTurbine = generator as SteamTurbine;
//         if (steamTurbine != null)
//         {
//             num += steamTurbine.CurrentWattage;
//             continue;
//         }
//         SolarPanel solarPanel = generator as SolarPanel;
//         if (solarPanel != null)
//         {
//             num += solarPanel.CurrentWattage;
//             continue;
//         }
//         if (radiationGeneratorType != null && radiationWattageProp != null &&
//             radiationGeneratorType.IsInstanceOfType(generator))
//         {
//             num += (float)radiationWattageProp.GetValue(generator, null);
//             continue;
//         }
//         if (shinebugJarType != null && shinebugJarWattageProp != null &&
//             shinebugJarType.IsInstanceOfType(generator))
//         {
//             num += (float)shinebugJarWattageProp.GetValue(generator, null);
//             continue;
//         }
//         num += generator.IsProducingPower() ? generator.WattageRating : 0f;
//     }
//     return num;
// }

        private void UpdateBatteryStats(ushort circuitID)
        {
            this.storedEnergy = 0f;
            this.maxStoredEnergy = 0f;
            List<Battery> batteriesOnCircuit = Game.Instance.circuitManager.GetBatteriesOnCircuit(circuitID);
            if (batteriesOnCircuit == null)
            {
                return;
            }
            foreach (Battery battery in batteriesOnCircuit)
            {
                if (battery != null)
                {
                    this.storedEnergy += battery.JoulesAvailable;
                    this.maxStoredEnergy += battery.capacity;
                }
            }
        }

        public void Sim200ms(float dt)
        {
            if (!this.IsConnected && base.IsSwitchedOn)
            {
                this._powerGenerated = 0;
                this.Toggle();
                return;
            }
            if (!this.IsConnected)
            {
                this._powerGenerated = 0;
                return;
            }
            if (this.IsConnected)
            {
                ushort circuitID = Game.Instance.circuitManager.GetCircuitID(this.PowerCell);
                // this._powerGenerated = Mathf.RoundToInt(this.GetWattsGeneratedByCircuit(circuitID));
                this._powerGenerated = Mathf.RoundToInt(this.GetActualWattsGeneratedByCircuit(circuitID));
                if (this._powerGenerated < 0)
                {
                    this._powerGenerated = 0;
                }
                this.UpdateBatteryStats(circuitID);
                if (this._activateAboveThreshold)
                {
                    if ((float)this._powerGenerated > this._threshold && !base.IsSwitchedOn)
                    {
                        this.Toggle();
                        return;
                    }
                    if ((float)this._powerGenerated <= this._threshold && base.IsSwitchedOn)
                    {
                        this.Toggle();
                        return;
                    }
                }
                else if (!this._activateAboveThreshold)
                {
                    if ((float)this._powerGenerated < this._threshold && !base.IsSwitchedOn)
                    {
                        this.Toggle();
                        return;
                    }
                    if ((float)this._powerGenerated >= this._threshold && base.IsSwitchedOn)
                    {
                        this.Toggle();
                    }
                }
            }
        }

        private void OnSwitchToggled(bool toggledOn)
        {
            this.UpdateLogicCircuit();
            this.UpdateVisualState(false);
        }

        private void UpdateVisualState(bool force = false)
        {
            KBatchedAnimController component = base.GetComponent<KBatchedAnimController>();
            if (this._wasOn != this.switchedOn || force)
            {
                this._wasOn = this.switchedOn;
                component.Play((!this.switchedOn) ? "on_pst" : "on_pre", KAnim.PlayMode.Once, 1f, 0f);
                component.Queue((!this.switchedOn) ? "off" : "on", KAnim.PlayMode.Once, 1f, 0f);
            }
            component.TintColour = new Color32(byte.MaxValue, 150, 150, byte.MaxValue);
        }

        private void UpdateLogicCircuit()
        {
            base.GetComponent<LogicPorts>().SendSignal(LogicSwitch.PORT_ID, this.switchedOn ? 1 : 0);
        }
        protected override void UpdateSwitchStatus()
{
    StatusItem status_item = this.switchedOn ? Db.Get().BuildingStatusItems.LogicSensorStatusActive : Db.Get().BuildingStatusItems.LogicSensorStatusInactive;
    base.GetComponent<KSelectable>().SetStatusItem(Db.Get().StatusItemCategories.Power, status_item, null);
}

        public string ResolveStringCallback(string str, object data)
        {
            PowerSensorProduction powerSensorProduction = (PowerSensorProduction)data;
            str = str.Replace("{JoulesAvailable}", GameUtil.GetFormattedJoules(powerSensorProduction.storedEnergy, "F1", GameUtil.TimeSlice.None));
            str = str.Replace("{JoulesCapacity}", GameUtil.GetFormattedJoules(powerSensorProduction.maxStoredEnergy, "F1", GameUtil.TimeSlice.None));
            str = str.Replace("{WattsGenerated}", GameUtil.GetFormattedWattage((float)powerSensorProduction._powerGenerated));
            return str;
        }

        public string Format(float value, bool units)
        {
            if (units)
            {
                return GameUtil.GetFormattedInt((float)Mathf.RoundToInt(value), GameUtil.TimeSlice.None) + " " + this.ThresholdValueUnits();
            }
            return GameUtil.GetFormattedInt((float)Mathf.RoundToInt(value), GameUtil.TimeSlice.None);
        }

        public float ProcessedSliderValue(float input)
        {
            return (float)Mathf.RoundToInt(input);
        }

        public float ProcessedInputValue(float input)
        {
            return (float)Mathf.RoundToInt(input);
        }

        public static StatusItem PowerSensorStatus;

        [SerializeField]
        [Serialize]
        private float _threshold;

        [SerializeField]
        [Serialize]
        private bool _activateAboveThreshold = true;

        private bool _wasOn;

        public int _powerGenerated;

        private float storedEnergy;

        private float maxStoredEnergy;

        private Guid statusGUID;

        [MyCmpReq]
        private Operational operational;
    }
}