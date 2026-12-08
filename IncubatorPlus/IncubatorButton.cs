using System;
using KSerialization;
using UnityEngine;

namespace IncubatorPlus
{
    [SerializationConfig(MemberSerialization.OptIn)]
    public class Eggbutton : KMonoBehaviour
    {
        [Serialize]
        public bool autoremove = false;

        private int refreshMenuHandle = -1;
        private int copySettingsHandle = -1;

        protected override void OnSpawn()
        {
            base.OnSpawn();

            // 493375141 = RefreshUserMenu
            this.refreshMenuHandle = base.Subscribe(
                493375141,
                Eggbutton.OnRefreshUserMenuDelegate,
                this);

            // -905833192 = CopySettings
            this.copySettingsHandle = base.Subscribe(
                -905833192,
                Eggbutton.OnCopySettingsDelegate,
                this);
        }

        protected override void OnCleanUp()
        {
            if (this.refreshMenuHandle != -1)
                base.Unsubscribe(ref this.refreshMenuHandle);

            if (this.copySettingsHandle != -1)
                base.Unsubscribe(ref this.copySettingsHandle);

            base.OnCleanUp();
        }

        private void OnRefreshUserMenu(object data)
        {
            string label = this.autoremove
                ? MODSTRINGS.INCUBATORBUTTON.AUTOREMOVEDISABLENAME
                : MODSTRINGS.INCUBATORBUTTON.AUTOREMOVEACTIVENAME;

            string tooltip = this.autoremove
                ? MODSTRINGS.INCUBATORBUTTON.AUTOREMOVEDISABLETOOLTIP
                : MODSTRINGS.INCUBATORBUTTON.AUTOREMOVEACTIVETOOLTIP;

            Game.Instance.userMenu.AddButton(
                base.gameObject,
                new KIconButtonMenu.ButtonInfo(
                    "action_mirror",
                    label,
                    new System.Action(this.ToggleAutoremove),
                    global::Action.Disconnect,
                    null, null, null,
                    tooltip,
                    true),
                1f);
        }

        private void ToggleAutoremove()
        {
            this.autoremove = !this.autoremove;

            // sem isso o botão não atualiza até você reabrir o card
            Game.Instance.userMenu.Refresh(base.gameObject);
        }

        private void OnCopySettings(object data)
        {
            Eggbutton source = ((GameObject)data).GetComponent<Eggbutton>();
            if (source == null) return;

            this.autoremove = source.autoremove;
            Game.Instance.userMenu.Refresh(base.gameObject);
        }

        private static readonly Action<object, object> OnRefreshUserMenuDelegate =
            delegate(object component, object data)
            {
                ((Eggbutton)component).OnRefreshUserMenu(data);
            };

        private static readonly Action<object, object> OnCopySettingsDelegate =
            delegate(object component, object data)
            {
                ((Eggbutton)component).OnCopySettings(data);
            };
    }
}