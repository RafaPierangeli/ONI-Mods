// namespace AutoSweeperPlus
// {
// 	public sealed class HarvestCheckboxMirror :
// 		GameStateMachine<HarvestCheckboxMirror, HarvestCheckboxMirror.Instance, IStateMachineTarget, HarvestCheckboxMirror.Def>
// 	{
// 		public GameStateMachine<HarvestCheckboxMirror, HarvestCheckboxMirror.Instance, IStateMachineTarget, HarvestCheckboxMirror.Def>.State idle;

// 		public override void InitializeStates(out StateMachine.BaseState default_state)
// 		{
// 			default_state = this.idle;
// 		}

// 		public sealed class Def : StateMachine.BaseDef
// 		{
// 		}

// 		public new sealed class Instance : GameStateMachine<HarvestCheckboxMirror, HarvestCheckboxMirror.Instance, IStateMachineTarget, HarvestCheckboxMirror.Def>.GameInstance, ICheckboxControl
// 		{
// 			private SweeperHarvester harvester;

// 			public Instance(IStateMachineTarget master, HarvestCheckboxMirror.Def def) : base(master, def)
// 			{
// 			}

// 			private SweeperHarvester Harvester
// 			{
// 				get
// 				{
// 					if (this.harvester == null)
// 						this.harvester = base.GetComponent<SweeperHarvester>();
// 					return this.harvester;
// 				}
// 			}

// 			public string CheckboxTitleKey => "STRINGS.UI.UISIDESCREENS.SWEEPERHARVEST.TITLE";

// 			public string CheckboxLabel
// 			{
// 				get
// 				{
// 					if (this.Harvester == null)
// 						return Strings.Get("STRINGS.UI.UISIDESCREENS.SWEEPERHARVEST.LABEL");
// 					return this.Harvester.CheckboxLabel;
// 				}
// 			}

// 			public string CheckboxTooltip
// 			{
// 				get
// 				{
// 					if (this.Harvester == null)
// 						return "";
// 					return this.Harvester.CheckboxTooltip;
// 				}
// 			}

// 			public bool GetCheckboxValue()
// 			{
// 				return this.Harvester != null && this.Harvester.GetCheckboxValue();
// 			}

// 			public void SetCheckboxValue(bool value)
// 			{
// 				if (this.Harvester != null)
// 					this.Harvester.SetCheckboxValue(value);
// 			}
// 		}
// 	}
// }