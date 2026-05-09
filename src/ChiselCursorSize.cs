namespace ChiselCursorSize
{
    public class Core : Vintagestory.API.Common.ModSystem
    {
        [System.Diagnostics.CodeAnalysis.AllowNull]
        ChiselCursorSize.ChiselSystem.Gui.ResizeChiselDialog dialog;

        [System.Diagnostics.CodeAnalysis.AllowNull]
        private HarmonyLib.Harmony harmony;

        [System.Diagnostics.CodeAnalysis.AllowNull]
        public ChiselCursorSize.ChiselCursorState ChiselCursor;


        // Called on server and client
        public override void Start(Vintagestory.API.Common.ICoreAPI api)
        {
            base.Start(api);
        }

        public override void AssetsFinalize(Vintagestory.API.Common.ICoreAPI api)
        {
            api.World.Logger.Event("#### '{0}' Loaded ####", Mod.Info.Name);
        }

        public override void StartServerSide(Vintagestory.API.Server.ICoreServerAPI api)
        {
            this.harmony = new HarmonyLib.Harmony(this.Mod.Info.ModID);
            harmony.PatchAll();
        }

        public override void StartClientSide(Vintagestory.API.Client.ICoreClientAPI api)
        {
            this.ChiselCursor = new ChiselCursorSize.ChiselCursorState(api);
            this.ChiselCursor.InitializeClient();
            this.harmony = new HarmonyLib.Harmony(this.Mod.Info.ModID);
            harmony.PatchAll();
        }
    }
}
