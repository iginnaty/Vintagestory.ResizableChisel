using HarmonyLib;

namespace ResizableChisel
{
    public class Mod : Vintagestory.API.Common.ModSystem
    {
        public static readonly string Key = "resizablechisel";
        public static string? ModID { get; private set; }
        private HarmonyLib.Harmony? harmony;

        public static ResizableChisel.State.ClientState? ClientState { get; private set; }
        public static ResizableChisel.State.ServerState? ServerState { get; private set; }

        // Called on server and client
        public override void Start(Vintagestory.API.Common.ICoreAPI api)
        {
            base.Start(api);
            ResizableChisel.Mod.ModID = this.Mod.Info.ModID;
        }

        public override void AssetsFinalize(Vintagestory.API.Common.ICoreAPI api)
        {
            api.World.Logger.Event("# '{0}' Loaded", Mod.Info.Name);
        }

        public override void StartServerSide(Vintagestory.API.Server.ICoreServerAPI api)
        {
            this.harmony = new HarmonyLib.Harmony(this.Mod.Info.ModID);
            harmony.PatchAll();

            ResizableChisel.Mod.ServerState = new ResizableChisel.State.ServerState(api);
        }

        public override void StartClientSide(Vintagestory.API.Client.ICoreClientAPI api)
        {
            this.harmony = new HarmonyLib.Harmony(this.Mod.Info.ModID);
            harmony.PatchAll();

            ResizableChisel.Mod.ClientState = new ResizableChisel.State.ClientState(api);
            ResizableChisel.Mod.ClientState.InitializeClient();
        }

        public override void Dispose()
        {
            if (this.harmony != null)
            {
                this.harmony.UnpatchAll(ResizableChisel.Mod.ModID);
            }
        }
    }
}
