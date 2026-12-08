using System;
using System.Linq;
using HarmonyLib;
using UnityEngine;
using UnityEngine.UI;

namespace HoldConstruction
{
	// Token: 0x0200001A RID: 26
	[HarmonyPatch(typeof(PriorityScreen))]
	public class PriorityScreen_Patches : MonoBehaviour_Patches<PriorityScreen>
	{
		// Token: 0x06000040 RID: 64 RVA: 0x00002C58 File Offset: 0x00000E58
		[HarmonyPatch("InstantiateButtons")]
		[HarmonyPrefix]
		public static void InstantiateButtons_Prefix(PriorityScreen __instance, KButton ___button_priorityMenu, PriorityButton ___buttonPrefab_basic, KToggle ___button_toggleHigh)
		{
			Transform parent = ___button_priorityMenu.transform.parent;
			GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(parent.gameObject, parent.parent);
			gameObject.transform.SetAsFirstSibling();
			KButton componentInChildrenOnly = gameObject.GetComponentInChildrenOnly<KButton>();
			KToggle component = UnityEngine.Object.Instantiate<GameObject>(___button_toggleHigh.gameObject, componentInChildrenOnly.transform.parent).GetComponent<KToggle>();
			gameObject.gameObject.SetActive(false);
			gameObject.gameObject.name = "PrefixButtonWrapper";
			component.gameObject.name = "Button_Prefix";
			component.GetComponent<ImageToggleState>().SetColorStyle(componentInChildrenOnly.GetComponent<ImageToggleState>().colorStyleSetting);
			Component componentInChildren = component.GetComponentInChildren(typeof(LocText));
			if (componentInChildren != null)
			{
				UnityEngine.Object.Destroy(componentInChildren.gameObject);
			}
			Image image = (from img in componentInChildrenOnly.GetComponentsInChildren<Image>()
			where img.name == "Label"
			select img).FirstOrDefault<Image>();
			image.transform.SetParent(component.transform, false);
			UnityEngine.Object.Destroy(componentInChildrenOnly.gameObject);
			__instance.GetAuxData(true).Init(gameObject, component, image);
		}

		// Token: 0x0200001B RID: 27
		public class AuxData : MonoBehaviour_Patches<PriorityScreen>.BaseAuxData
		{
			// Token: 0x17000004 RID: 4
			// (get) Token: 0x06000042 RID: 66 RVA: 0x000023B0 File Offset: 0x000005B0
			// (set) Token: 0x06000043 RID: 67 RVA: 0x000023B8 File Offset: 0x000005B8
			public bool awake { get; private set; }

			// Token: 0x17000005 RID: 5
			// (get) Token: 0x06000044 RID: 68 RVA: 0x000023C1 File Offset: 0x000005C1
			// (set) Token: 0x06000045 RID: 69 RVA: 0x000023C9 File Offset: 0x000005C9
			public bool enabled { get; private set; }

			// Token: 0x17000006 RID: 6
			// (get) Token: 0x06000046 RID: 70 RVA: 0x000023D2 File Offset: 0x000005D2
			public bool isOn
			{
				get
				{
					return this.PrefixButton && this.PrefixButton.isOn;
				}
			}

			// Token: 0x06000047 RID: 71 RVA: 0x00002D7C File Offset: 0x00000F7C
			public void Init(GameObject prefixButtonContainer, KToggle prefixButton, Image prefixButtonImage)
			{
				if (this.awake)
				{
					global::Debug.Log(string.Format("Unbinding PSAUX from {0}", this.PrefixButton));
					this.PrefixButton.onValueChanged -= this.ToggleChanged;
				}
				global::Debug.Log(string.Format("Binding PSAUX on {0} to {1}, {2}, {3}", new object[]
				{
					base.Target,
					prefixButtonContainer,
					prefixButton,
					prefixButtonImage
				}));
				this.PrefixButtonContainer = prefixButtonContainer;
				this.PrefixButton = prefixButton;
				this.PrefixButtonImage = prefixButtonImage;
				this.PrefixTooltip = this.PrefixButton.GetComponent<ToolTip>();
				this.PrefixButton.onValueChanged += this.ToggleChanged;
				this.awake = true;
				if (this.enabled)
				{
					global::Debug.Log(string.Format("Finishing delayed enable with {0}, {1} ^ {2} = {3}", new object[]
					{
						this.sprite,
						this.initState,
						this.toggleState,
						this.initState ^ this.toggleState
					}));
					this.PrefixButtonImage.sprite = this.sprite;
					this.PrefixButton.isOn = (this.initState ^ this.toggleState);
					this.Update();
				}
			}

			// Token: 0x06000048 RID: 72 RVA: 0x00002EB4 File Offset: 0x000010B4
			public void Enable(LocString tooltipOn, LocString tooltipOff, HashedString icon, Deconstructable deconstructable = null, bool initState = false)
			{
				global::Debug.Log(string.Format("Enabling PS AUX on {0} with {1}, {2}, {3}, {4}, {5}", new object[]
				{
					base.Target,
					tooltipOn,
					tooltipOff,
					icon,
					deconstructable,
					initState
				}));
				this.tooltipOn = tooltipOn;
				this.tooltipOff = tooltipOff;
				this.Deconstructable = deconstructable;
				this.sprite = Assets.GetSprite(icon);
				this.initState = initState;
				if (this.enabled)
				{
					if (this.awake)
					{
						this.PrefixButtonImage.sprite = this.sprite;
						this.PrefixButton.isOn = (initState ^ this.toggleState);
						this.PrefixButtonContainer.SetActive(true);
						this.Update();
					}
					return;
				}
				this.enabled = true;
				if (!this.awake)
				{
					return;
				}
				global::Debug.Log("Already awake, finishing enable");
				this.PrefixButtonImage.sprite = this.sprite;
				this.PrefixButton.isOn = (initState ^ this.toggleState);
				this.PrefixButtonContainer.SetActive(true);
				this.Update();
			}

			// Token: 0x06000049 RID: 73 RVA: 0x00002FC4 File Offset: 0x000011C4
			public void Disable()
			{
				global::Debug.Log(string.Format("Disabling PS AUX on {0}, awake = {1}, prev enabled = {2}", base.Target, this.awake, this.enabled));
				this.enabled = false;
				this.Deconstructable = null;
				this.PrefixButtonContainer.SetActive(false);
			}

			// Token: 0x0600004A RID: 74 RVA: 0x00003018 File Offset: 0x00001218
			public void Toggle(bool? value = null)
			{
				bool flag = (value == null) ? (!this.toggleState) : value.Value;
				if (flag != this.toggleState)
				{
					global::Debug.Log(string.Format("Toggling state for {0} (to {1} for {2})", base.Target, flag, value));
					this.toggleState = flag;
					this.PrefixButton.isOn = !this.PrefixButton.isOn;
					this.Update();
				}
			}

			// Token: 0x0600004B RID: 75 RVA: 0x00003094 File Offset: 0x00001294
			public void Update()
			{
				global::Debug.Log(string.Format("Updating tooltip of {0} for {1}", this.PrefixTooltip, base.Target));
				this.PrefixTooltip.SetSimpleTooltip(this.PrefixButton.isOn ? this.tooltipOff : this.tooltipOn);
			}

			// Token: 0x0600004C RID: 76 RVA: 0x000030E8 File Offset: 0x000012E8
			internal void ToggleChanged(bool value)
			{
				global::Debug.Log(string.Format("Reported toggle {0} changed to {1} for {2}", this.PrefixButton, value, base.Target));
				Deconstructable deconstructable = this.Deconstructable;
				if (deconstructable != null)
				{
					Deconstructable_Patches.AuxData auxData = deconstructable.GetAuxData(true);
					if (auxData != null)
					{
						auxData.UpdateWillHold(value);
					}
				}
				this.Update();
			}

			// Token: 0x0400001A RID: 26
			internal GameObject PrefixButtonContainer;

			// Token: 0x0400001B RID: 27
			private KToggle PrefixButton;

			// Token: 0x0400001C RID: 28
			private Image PrefixButtonImage;

			// Token: 0x0400001D RID: 29
			private ToolTip PrefixTooltip;

			// Token: 0x0400001F RID: 31
			public LocString tooltipOn;

			// Token: 0x04000020 RID: 32
			public LocString tooltipOff;

			// Token: 0x04000021 RID: 33
			private Sprite sprite;

			// Token: 0x04000022 RID: 34
			private bool initState;

			// Token: 0x04000023 RID: 35
			public Deconstructable Deconstructable;

			// Token: 0x04000025 RID: 37
			private bool toggleState;
		}
	}
}
