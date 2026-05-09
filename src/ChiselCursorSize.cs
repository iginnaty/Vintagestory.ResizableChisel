using ChiselCursorSize.ChiselSystem;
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

        public static ResizableChiselSystem ChiselState { get; private set; } = new();

        // Called on server and client
        public override void Start(Vintagestory.API.Common.ICoreAPI api)
        {
            base.Start(api);
        }

        public override void AssetsFinalize(ICoreAPI api)
        {
            api.World.Logger.Event("#### '{0}' Loaded ####", Mod.Info.Name);
        }

        public override void StartServerSide(Vintagestory.API.Server.ICoreServerAPI api)
        {
        }

        public override void StartClientSide(Vintagestory.API.Client.ICoreClientAPI api)
        {
            api.Input.RegisterHotKey(
                ChiselCursorSize.Gui.ResizeChiselDialog.KeyCode,
                "chiselcursorsize-dialog-open",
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
