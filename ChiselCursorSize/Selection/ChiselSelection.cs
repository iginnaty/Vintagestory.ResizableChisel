namespace ChiselCursorSize.Selection
{
    public class ChiselSelection : CuboidSelection
    {
        public static readonly ChiselSelection Default = new ChiselSelection(16, 16, 2);
        public bool AutoRotate { get; init; }
        public bool SnapToGrid { get; init; }
        public int SizeX { get; init; }
        public int SizeY { get; init; }
        public int SizeZ { get; init; }

        public ChiselSelection(int sizeX, int sizeY, int sizeZ)
            : base(sizeX, sizeY, sizeZ)
        {
            AutoRotate = true;
            SnapToGrid = true;
        }

        public ChiselSelection(Vintagestory.API.Common.IPlayer player)
            : base(Default.X, Default.Y, Default.Z)
        {
            if (
                player.InventoryManager.ActiveTool != Vintagestory.API.Common.EnumTool.Chisel ||
                player.InventoryManager.ActiveHotbarSlot == null ||
                player.InventoryManager.ActiveHotbarSlot.Itemstack == null
            )
            {
                return;
            }

            Vintagestory.API.Datastructures.ITreeAttribute attributes = player.InventoryManager.ActiveHotbarSlot.Itemstack.Attributes;
            AutoRotate = attributes.GetAsBool("AutoRotate");
            SnapToGrid = attributes.GetAsBool("SnapToGrid");

            if (
                !AutoRotate ||
                Vintagestory.API.MathTools.BlockFacing.HorizontalFromYaw(player.Entity.Pos.Yaw).Axis == Vintagestory.API.MathTools.EnumAxis.Z
            )
            {
                X = attributes.TryGetInt("SizeX") ?? Default.X;
                Y = attributes.TryGetInt("SizeY") ?? Default.Y;
                Z = attributes.TryGetInt("SizeZ") ?? Default.Z;
            }
            else
            {
                X = attributes.TryGetInt("SizeX") ?? Default.Z;
                Y = attributes.TryGetInt("SizeY") ?? Default.Y;
                Z = attributes.TryGetInt("SizeZ") ?? Default.X;
            }
        }
    }
}
