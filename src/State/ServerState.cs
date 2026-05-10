namespace ResizableChisel.State
{
    public class ServerState : ResizableChisel.State.BaseState
    {
        protected Vintagestory.API.Server.ICoreServerAPI ServerAPI;
        protected readonly Vintagestory.API.Server.IServerNetworkChannel Connection;
        protected ResizableChisel.Cursor.ChiselCursor Cursor;

        public override Vintagestory.API.Common.ICoreAPI GetAPI()
        {
            return this.ServerAPI;
        }
        public ServerState(Vintagestory.API.Server.ICoreServerAPI api)
        {
            this.ServerAPI = api;
            this.Cursor = new();
            this.Connection = this.ServerAPI.Network
                .RegisterChannel(ResizableChisel.Mod.ModID)
                .RegisterMessageType<ResizableChisel.Net.Packet.Cursor>()
                .SetMessageHandler<ResizableChisel.Net.Packet.Cursor>(this.HandleCursorPacket)
            ;
        }

        protected void HandleCursorPacket(Vintagestory.API.Server.IServerPlayer sender, ResizableChisel.Net.Packet.Cursor message)
        {
            this.Cursor = ResizableChisel.Net.Packet.ToCursor(message);
        }
    }
}
