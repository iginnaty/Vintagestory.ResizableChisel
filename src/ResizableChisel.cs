namespace ResizableChisel
{
    public class Mod : Vintagestory.API.Common.ModSystem
    {
        public static readonly string Key = "resizablechisel";
        private HarmonyLib.Harmony? harmony;
        private ResizableChisel.ResizableChiselState? ModState;

        // Called on server and client
        public override void Start(Vintagestory.API.Common.ICoreAPI api)
        {
            base.Start(api);
        }

        public override void AssetsFinalize(Vintagestory.API.Common.ICoreAPI api)
        {
            api.World.Logger.Event("# '{0}' Loaded", Mod.Info.Name);
        }

        public override void StartServerSide(Vintagestory.API.Server.ICoreServerAPI api)
        {
            this.harmony = new HarmonyLib.Harmony(this.Mod.Info.ModID);
            harmony.PatchAll();
        }

        public override void StartClientSide(Vintagestory.API.Client.ICoreClientAPI api)
        {
            this.ModState = new ResizableChisel.ResizableChiselState(api);
            this.ModState.InitializeClient();
            this.harmony = new HarmonyLib.Harmony(this.Mod.Info.ModID);
            harmony.PatchAll();
        }
    }
}
