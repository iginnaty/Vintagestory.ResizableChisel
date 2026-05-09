namespace ChiselCursorSize
{
    public class ChiselCursorState
    {
        private Vintagestory.API.Client.ICoreClientAPI ClientAPI;
        private ChiselCursorSize.ChiselSystem.Gui.ResizeChiselDialog PlayerDialog;
        private ChiselCursorSize.ChiselSystem.Cursor.ResizableCursor Cursor = new();

        public ChiselCursorState(Vintagestory.API.Client.ICoreClientAPI api)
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
                ChiselCursorSize.ChiselSystem.Gui.ResizeChiselDialog.KeyCode,
                "chiselcursorsize-dialog-open",
                ChiselCursorSize.ChiselSystem.Gui.ResizeChiselDialog.HotKey,
                Vintagestory.API.Client.HotkeyType.GUIOrOtherControls
            );

            this.ClientAPI.Input.SetHotKeyHandler(
                ChiselCursorSize.ChiselSystem.Gui.ResizeChiselDialog.KeyCode,
                OnGuiKeyCombination
            );

            this.PlayerDialog.RegisterCursorSizeChangeListener(this.UpdateCursorSize);
        }

        private bool OnGuiKeyCombination(Vintagestory.API.Client.KeyCombination keyCombo)
        {
            if (this.PlayerDialog.IsOpened())
            {
                this.PlayerDialog.TryClose();
            }
            else
            {
                this.PlayerDialog.LoadCursorSize(this.Cursor);
                this.PlayerDialog.TryOpen();
            }
            return true;
        }

        private bool UpdateCursorSize(Vintagestory.API.MathTools.Vec3i newCursorSize)
        {
            this.Cursor.Set(newCursorSize);
            return true;
        }

        public ChiselCursorSize.ChiselSystem.Cursor.ResizableCursor GetCursor()
        {
            return this.Cursor;
        }
    }
}
