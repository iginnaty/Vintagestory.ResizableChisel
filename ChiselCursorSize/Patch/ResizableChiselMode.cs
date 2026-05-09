namespace ChiselCursorSize.Patch
{
    public class ResizableChiselMode : VSSurvivalMod.Systems.ChiselModes.ChiselMode
    {
        private static readonly uint VoxelLimit = 512;
        private static readonly int IconCoord = 0;
        private static readonly int IconDimension = 48;

        public override Vintagestory.API.Client.DrawSkillIconDelegate DrawAction(Vintagestory.API.Client.ICoreClientAPI clientAPI)
        {
            return delegate(Cairo.Context context, int x, int y, float w, float h, double[] rgba)
            {
                clientAPI.Gui.DrawSvg(
                    ((Vintagestory.API.Common.ICoreAPI)clientAPI).Assets.Get("textures/icons/cube.svg"),
                    (Cairo.ImageSurface)context.GetTarget(),
                    context.Matrix,
                    IconCoord,
                    IconCoord,
                    IconDimension,
                    IconDimension,
                    (int?)Vintagestory.API.MathTools.ColorUtil.ColorFromRgba(rgba)
                );
            };
        }

        public override bool Apply(Vintagestory.GameContent.BlockEntityChisel chiselEntity, Vintagestory.API.Common.IPlayer byPlayer, Vintagestory.API.MathTools.Vec3i voxelPos, Vintagestory.API.MathTools.BlockFacing facing, bool isBreak, byte currentMaterialIndex)
        {
            Selection.ChiselSelection selection = new(byPlayer);
            if (isBreak)
            {
                return SetVoxel(chiselEntity, byPlayer, voxelPos, selection, false, currentMaterialIndex);
            }
            voxelPos += selection;
            if (
                voxelPos.X >= 0 && voxelPos.X < 16 &&
                voxelPos.Y >= 0 && voxelPos.Y < 16 &&
                voxelPos.Z >= 0 && voxelPos.Z < 16
            )
            {
                return SetVoxel(chiselEntity, byPlayer, voxelPos, selection, true, currentMaterialIndex);
            }
            return false;
        }

        private bool SetVoxel(Vintagestory.GameContent.BlockEntityChisel chiselEntity, Vintagestory.API.Common.IPlayer byPlayer, Vintagestory.API.MathTools.Vec3i voxelPos, Selection.ChiselSelection selection, bool add, byte currentMaterialIndex)
        {
            return false;
        }
    }
}
