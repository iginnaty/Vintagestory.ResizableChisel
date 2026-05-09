namespace ChiselCursorSize.ChiselSystem
{
    public class ChiselOperator
    {
        private static readonly Vintagestory.API.MathTools.EnumAxis CursorSize;
        private readonly Vintagestory.API.Common.IPlayer player;
        private readonly Vintagestory.API.Datastructures.ITreeAttribute attributes;

        private ChiselOperator(Vintagestory.API.Common.IPlayer player, Vintagestory.API.Datastructures.ITreeAttribute attributes)
        {
            this.player = player;
            this.attributes = attributes;
        }

        public bool isHorizontallyAligned()
        {
            if (this.player == null)
            {
                return false;
            }

            return Vintagestory.API.MathTools.BlockFacing.HorizontalFromYaw(this.player.Entity.Pos.Yaw).Axis != Vintagestory.API.MathTools.EnumAxis.Y;
        }

        public static bool HoldingChisel(Vintagestory.API.Common.IPlayer player)
        {
            return player == null || player.InventoryManager.ActiveTool == Vintagestory.API.Common.EnumTool.Chisel;
        }
    }
}
