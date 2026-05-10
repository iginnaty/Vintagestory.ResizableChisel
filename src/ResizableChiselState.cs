namespace ResizableChisel
{
    public class ResizableChiselState
    {
        private Vintagestory.API.Client.ICoreClientAPI ClientAPI;
        private ResizableChisel.Gui.Dialog PlayerDialog;

        public ResizableChiselState(Vintagestory.API.Client.ICoreClientAPI api)
        {
            this.ClientAPI = api;
            this.PlayerDialog = new(this.ClientAPI);
        }

        public void InitializeClient()
        {
            this.InitializeDialogSystem();
        }

        private void InitializeDialogSystem()
        {
            this.ClientAPI.Input.RegisterHotKey(
                ResizableChisel.Gui.Dialog.ToggleKeyCode,
                ResizableChisel.Mod.Key + "-dialog-open",
                ResizableChisel.Gui.Dialog.HotKey,
                Vintagestory.API.Client.HotkeyType.GUIOrOtherControls
            );

            this.ClientAPI.Input.SetHotKeyHandler(
                ResizableChisel.Gui.Dialog.ToggleKeyCode,
                OnGuiKeyCombination
            );

            this.PlayerDialog.RegisterCursorSizeChangeListener(this.LogChange);
        }

        private bool OnGuiKeyCombination(Vintagestory.API.Client.KeyCombination keyCombo)
        {
            if (this.PlayerDialog.IsOpened())
            {
                this.PlayerDialog.TryClose();
            }
            else
            {
                this.PlayerDialog.TryOpen();
            }
            return true;
        }

        public bool LogChange(Vintagestory.API.MathTools.Vec3i updatedValues)
        {
            ClientAPI.SendChatMessage($"Value: ({updatedValues.X},{updatedValues.Y},{updatedValues.Z})");
            return true;
        }
    }
}
