namespace ResizableChisel.State
{
    public class ServerState : ResizableChisel.State.BaseState
    {
        private Vintagestory.API.Server.ICoreServerAPI ServerAPI;

        public override Vintagestory.API.Common.ICoreAPI GetAPI()
        {
            return this.ServerAPI;
        }
        public ServerState(Vintagestory.API.Server.ICoreServerAPI api)
        {
            this.ServerAPI = api;
        }
    }
}
