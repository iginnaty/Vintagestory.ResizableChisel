namespace ResizableChisel.State
{
    public class ClientState : ResizableChisel.State.BaseState
    {
        protected ResizableChisel.Gui.Dialog PlayerDialog;
        protected readonly Vintagestory.API.Client.ICoreClientAPI ClientAPI;
        protected readonly Vintagestory.API.Client.IClientNetworkChannel Connection;
        protected ResizableChisel.Cursor.ChiselCursor Cursor;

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
            this.Cursor = new();
        }

        public bool SetCursor(ResizableChisel.Cursor.ChiselCursor cursor)
        {
            this.Cursor = cursor;
            this.Connection.SendPacket<ResizableChisel.Net.Packet.Cursor>(ResizableChisel.Net.Packet.FromChisel(cursor));
            return true;
        }

        public void InitializeClient()
        {
            this.InitializeDialogSystem();
        }

        protected void InitializeDialogSystem()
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

        protected bool OnGuiKeyCombination(Vintagestory.API.Client.KeyCombination keyCombo)
        {
            if (this.PlayerDialog.IsOpened())
            {
                this.PlayerDialog.TryClose();
            }
            else
            {
                this.PlayerDialog.UpdateCursorState(this.Cursor);
                this.PlayerDialog.TryOpen();
            }
            return true;
        }

        public bool LogChange(ResizableChisel.Cursor.ChiselCursor cursor)
        {
            ClientAPI.ShowChatMessage(cursor.ToString());
            this.SetCursor(cursor);
            return true;
        }
    }
}
