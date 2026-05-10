namespace ResizableChisel.State
{
    public class ClientState : ResizableChisel.State.BaseState
    {
        private ResizableChisel.Gui.Dialog PlayerDialog;
        private readonly Vintagestory.API.Client.ICoreClientAPI ClientAPI;
        private readonly Vintagestory.API.Client.IClientNetworkChannel Connection;
        private ResizableChisel.Cursor.ChiselSelection ChiselCursor;

        public override Vintagestory.API.Common.ICoreAPI GetAPI()
        {
            return this.ClientAPI;
        }

        public ClientState(Vintagestory.API.Client.ICoreClientAPI api)
        {
            this.ClientAPI = api;
            this.PlayerDialog = new(this.ClientAPI);
            this.Connection = this.ClientAPI.Network
                .RegisterChannel(ResizableChisel.Mod.ModID)
                .RegisterMessageType<ResizableChisel.Net.Packet.Cursor>()
            ;
        }

        public bool SetCursor(ResizableChisel.Cursor.ChiselSelection cursor)
        {
            this.ChiselCursor = cursor;
            this.Connection.SendPacket<ResizableChisel.Net.Packet.Cursor>(ResizableChisel.Net.Packet.FromChisel(cursor, cursor, 0));
            return true;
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
            ClientAPI.ShowChatMessage($"Value: ({updatedValues.X},{updatedValues.Y},{updatedValues.Z})");
            return true;
        }
    }
}
