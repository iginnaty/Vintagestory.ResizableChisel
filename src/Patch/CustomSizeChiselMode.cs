using Cairo;
using HarmonyLib;
using System;
using System.Collections.Generic;
using System.Text;
using Vintagestory.API.Client;
using Vintagestory.API.Common;
using Vintagestory.API.MathTools;
using Vintagestory.GameContent;

namespace ChiselCursorSize.Patch
{
    public class CustomSizeChiselMode : VSSurvivalMod.Systems.ChiselModes.ChiselMode
    {
        public override DrawSkillIconDelegate DrawAction(ICoreClientAPI clientAPI)
        {
            return delegate (Context context, int xPosition, int yPosition, float width, float height, double[] rgba)
            {
                clientAPI.Gui.DrawSvg(
                    clientAPI.Assets.Get("chiselcursorsize:textures/icons/cube.svg"),
                    (ImageSurface)context.GetTarget(),
                    context.Matrix,
                    0, 0,
                    48, 48,
                    Vintagestory.API.MathTools.ColorUtil.ColorFromRgba(rgba)
                );
            };
        }

        public override bool Apply(BlockEntityChisel chiselBlock, Vintagestory.API.Common.IPlayer player, Vec3i position, BlockFacing facing, bool isBreak, byte materialIndex)
        {
            ChiselCursorSize.ChiselSystem.Cursor.ResizableCursor cursor = new(1, 2, 4);

            if (isBreak)
            {
                return this.TrySetVoxel(chiselBlock, player, position, cursor, false, materialIndex);
            }

            cursor.Apply(facing.Normali);

            if (cursor.X >= 0 && cursor.X < 16 && cursor.Y >= 0 && cursor.Y < 16 && cursor.Z >= 0 && cursor.Z < 16)
            {
                return this.TrySetVoxel(chiselBlock, player, position, cursor, true, materialIndex);
            }

            return false;
        }

        private bool TrySetVoxel(BlockEntityChisel chiselBlock, Vintagestory.API.Common.IPlayer player, Vec3i cursorPosition, ChiselCursorSize.ChiselSystem.Cursor.ResizableCursor cursorSize, bool add, byte materialIndex)
        {
            if (
                player.WorldData.CurrentGameMode != EnumGameMode.Creative &&
                false
            )
            {
                if (chiselBlock.Api.Side == EnumAppSide.Client && chiselBlock.Api is ICoreClientAPI)
                {
                    ((ICoreClientAPI)chiselBlock.Api).TriggerIngameError(this, "chiselcursorsize-voxel-sizelimit", Vintagestory.API.Config.Lang.Get("chiselcursorsize:error-cursor-sizelimit"));
                }
                return false;
            }

            if (add && chiselBlock.AvailMaterialQuantities != null)
            {
                CuboidWithMaterial cuboid = new();
                int usedMaterialVoxels = 0;
                foreach (uint voxelCuboid in chiselBlock.VoxelCuboids)
                {
                    // side-effect: .FromUint(..., cuboid) modifies cuboid
                    BlockEntityMicroBlock.FromUint(voxelCuboid, cuboid);
                    if (cuboid.Material == materialIndex)
                    {
                        usedMaterialVoxels += cuboid.SizeXYZ;
                    }
                }
                usedMaterialVoxels += cursorSize.Volume;

                if (usedMaterialVoxels > chiselBlock.AvailMaterialQuantities[materialIndex])
                {
                    if (chiselBlock.Api.Side == EnumAppSide.Client && chiselBlock.Api is ICoreClientAPI)
                    {
                        ((ICoreClientAPI)chiselBlock.Api).TriggerIngameError(this, "chiselcursorsize-voxel-insufficientmaterial", Vintagestory.API.Config.Lang.Get("chiselcursorsize:error-cursor-insufficientmaterial"));
                    }
                    return false;
                }
            }

            if (!CustomSizeChiselMode.SetVoxel(chiselBlock, cursorPosition, cursorSize, add, materialIndex))
            {
                return false;
            }

            // spawn particles when breaking

            return true;
        }

        private static bool SetVoxel(BlockEntityChisel chiselBlock, Vec3i cursorPosition, ChiselCursorSize.ChiselSystem.Cursor.ResizableCursor cursorSize, bool add, byte materialIndex)
        {
            Vec3i blockChange = new(
                Math.Min(cursorPosition.X + cursorSize.X, 16),
                Math.Min(cursorPosition.Y + cursorSize.Y, 16),
                Math.Min(cursorPosition.Z + cursorSize.Z, 16)
            );
            bool success = false;
            BoolArray16x16x16 voxels = default;
            byte[,,] materials = default;

            chiselBlock.ConvertToVoxels(out voxels, out materials);
            for (int activeX = cursorPosition.X; activeX < blockChange.X; ++activeX)
            {
                for (int activeY = cursorPosition.Y; activeY < blockChange.Y; ++activeY)
                {
                    for (int activeZ = cursorPosition.Z; activeZ < blockChange.Z; ++activeZ)
                    {
                        if (add)
                        {
                            success |= !voxels[activeX, activeY, activeZ] || materials[activeX, activeY, activeZ] != materialIndex;
                            voxels[activeX, activeY, activeZ] = true;
                            materials[activeX, activeY, activeZ] = materialIndex;
                        }
                        else
                        {
                            success |= voxels[activeX, activeY, activeZ];
                            voxels[activeX, activeY, activeZ] = false;
                        }
                    }
                }
            }

            if (!success)
            {
                return false;
            }

            Traverse.Create(chiselBlock).Method("RebuildCuboidList", new object[2] { voxels, materials }).GetValue();
            chiselBlock.Api.World.BlockAccessor.TriggerNeighbourBlockUpdate(chiselBlock.Pos);
            return true;
        }
    }
}
