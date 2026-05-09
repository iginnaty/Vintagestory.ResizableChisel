using System.Linq.Expressions;
using Vintagestory.API.Common;
using Vintagestory.API.Config;

namespace ChiselCursorSize
{
    public class Core : Vintagestory.API.Common.ModSystem
    {
        [System.Diagnostics.CodeAnalysis.AllowNull]
        ChiselCursorSize.Gui.ResizeChiselDialog dialog;

        [System.Diagnostics.CodeAnalysis.AllowNull]
        private HarmonyLib.Harmony harmony;
        // Called on server and client
        // Useful for registering block/entity classes on both sides
        public override void Start(Vintagestory.API.Common.ICoreAPI api)
        {
            base.Start(api);
            api.World.Logger.Event("#### Starting '{0}' ####", Mod.Info.Name);
            // Mod.Logger.Notification("Hello from template mod: " + api.Side);
        }

        public override void AssetsFinalize(ICoreAPI api)
        {
            base.AssetsFinalize(api);
            api.World.Logger.Event("#### '{0}' Loaded ####", Mod.Info.Name);
        }

        public override void StartServerSide(Vintagestory.API.Server.ICoreServerAPI api)
        {
        }

        public override void StartClientSide(Vintagestory.API.Client.ICoreClientAPI api)
        {
            api.Input.RegisterHotKey(
                ChiselCursorSize.Gui.ResizeChiselDialog.KeyCode,
                "wah",
                Vintagestory.API.Client.GlKeys.R,
                Vintagestory.API.Client.HotkeyType.GUIOrOtherControls
            );

            this.dialog = new(api);

            api.Input.SetHotKeyHandler(
                ChiselCursorSize.Gui.ResizeChiselDialog.KeyCode,
                OnGuiKeyCombination
            );

            this.harmony = new HarmonyLib.Harmony(this.Mod.Info.ModID);
            harmony.PatchAll();
        }

        private bool OnGuiKeyCombination(Vintagestory.API.Client.KeyCombination keyCombo)
        {
            if (this.dialog.IsOpened())
            {
                this.dialog.TryClose();
            }
            else
            {
                this.dialog.TryOpen();
            }
            return true;
        }
    }
}
