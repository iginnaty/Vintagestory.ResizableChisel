using ChiselCursorSize.ChiselSystem.Cursor;
using HarmonyLib;
using System;
using System.Collections.Generic;
using System.Linq;
using Vintagestory.API.Client;
using Vintagestory.API.Common;
using Vintagestory.API.Common.Entities;
using Vintagestory.API.Config;
using Vintagestory.API.MathTools;
using Vintagestory.GameContent;
using VSSurvivalMod.Systems.ChiselModes;

namespace ChiselCursorSize.Patch
{
    [HarmonyPatch(typeof(BlockEntityChisel))]
    internal static class BlockEntityChiselPatch
    {
        [HarmonyPrefix]
        [HarmonyPatch("GetChiselSize")]
        public static bool GetChiselSize(BlockEntityChisel __instance, IPlayer player, ref int __result)
        {
            __result = __instance.GetChiselModeData(player)?.ChiselSize ?? 0;
            return false;
        }

        [HarmonyPrefix]
        [HarmonyPatch("GetSelectionBoxes")]
        private static bool GetSelectionBoxes(BlockEntityChisel __instance, IBlockAccessor world, BlockPos pos, IPlayer forPlayer, ref Cuboidf[] __result)
        {
            ICoreAPI api = ((BlockEntity)__instance).Api;
            if (api != null && (int)api.Side == 2 && __instance.DetailingMode)
            {
                if (forPlayer == null)
                {
                    forPlayer = ((IClientWorldAccessor)__instance.Api.World).Player;
                }
                Traverse traverse = Traverse.Create((object)__instance);
                Traverse<int> prevSize = traverse.Field<int>("prevSize");
                ChiselMode mode = __instance.GetChiselModeData(forPlayer);
                int nowSize = 0;
                if (mode is PrismaticCursor)
                {
                    nowSize = IPlayerPatch.GetChiselCursor(forPlayer).PackedData + 9;
                }
                else if (mode != null)
                {
                    nowSize = mode.ChiselSize;
                }
                if (prevSize.Value > 0 && prevSize.Value != nowSize)
                {
                    traverse.Field("selectionBoxesVoxels").SetValue((object)null);
                }
                prevSize.Value = nowSize;
                __result = traverse.Method("GetOrCreateVoxelSelectionBoxes", new object[1] { forPlayer }).GetValue<Cuboidf[]>();
            }
            else
            {
                __result = BlockEntityMicroBlockPatch.GetSelectionBoxes(__instance, world, pos, forPlayer);
            }
            return false;
        }

        [HarmonyPrefix]
        [HarmonyPatch("RegenSelectionBoxes")]
        private static bool RegenSelectionBoxes(BlockEntityChisel __instance, IWorldAccessor worldForResolve, IPlayer byPlayer)
        {
            if (!(__instance.GetChiselModeData(byPlayer) is PrismaticChiselMode))
            {
                return true;
            }

            BlockEntityMicroBlockPatch.RegenSelectionBoxes(__instance, worldForResolve, byPlayer);
            if (byPlayer != null)
            {
                RegenSelectionVoxelBoxes(__instance, IPlayerPatch.GetChiselCursor(byPlayer), false);
            }
            else
            {
                Traverse.Create((object)__instance).Field<Cuboidf[]?>("selectionBoxesVoxels").Value = null;
            }
            return false;
        }

        [HarmonyPrefix]
        [HarmonyPatch("GenerateSelectionVoxelBoxes")]
        private static bool GenerateSelectionVoxelBoxes(BlockEntityChisel __instance, IPlayer byPlayer)
        {
            if (!(__instance.GetChiselModeData(byPlayer) is PrismaticChiselMode))
            {
                return true;
            }
            RegenSelectionVoxelBoxes(__instance, IPlayerPatch.GetChiselCursor(byPlayer), true);
            return false;
        }

        private static void RegenSelectionVoxelBoxes(BlockEntityChisel entity, PrismaticCursor selection, bool mustLoad)
        {
            Traverse<Cuboidf[]> selectionBoxesVoxels = Traverse.Create((object)entity).Field<Cuboidf[]>("selectionBoxesVoxels");
            if (selectionBoxesVoxels.Value == null && !mustLoad)
            {
                return;
            }
            CuboidWithMaterial cuboid = Traverse.Create<BlockEntityMicroBlock>().Property("tmpCuboids", (object[]?)null).GetValue<CuboidWithMaterial[]>()[0];;
            float sx = (float)selection.X / 16f;
            float sy = (float)selection.Y / 16f;
            float sz = (float)selection.Z / 16f;
            HashSet<Cuboidf> boxes = new HashSet<Cuboidf>();
            for (int i = 0; i < ((BlockEntityMicroBlock)entity).VoxelCuboids.Count; i++)
            {
                BlockEntityMicroBlock.FromUint(((BlockEntityMicroBlock)entity).VoxelCuboids[i], cuboid);
                for (int x = ((Cuboidi)cuboid).X1; x < ((Cuboidi)cuboid).X2; x += selection.X)
                {
                    for (int y = ((Cuboidi)cuboid).Y1; y < ((Cuboidi)cuboid).Y2; y += selection.Y)
                    {
                        for (int z = ((Cuboidi)cuboid).Z1; z < ((Cuboidi)cuboid).Z2; z += selection.Z)
                        {
                            float px3 = (float)x / 16f;
                            float py3 = (float)y / 16f;
                            float pz3 = (float)z / 16f;
                            float px4 = CalculatePosTo(ref px3, sx);
                            float py4 = CalculatePosTo(ref py3, sy);
                            float pz4 = CalculatePosTo(ref pz3, sz);
                            boxes.Add(new Cuboidf(px3, py3, pz3, px4, py4, pz4));
                        }
                    }
                }
            }
            selectionBoxesVoxels.Value = boxes.ToArray();
            static float CalculatePosTo(ref float pos, float size)
            {
                float posTo = pos + size;
                if (posTo > 1f)
                {
                    pos = 0f;
                    return size;
                }
                return posTo;
            }
        }

        [HarmonyPrefix]
        [HarmonyPatch("SetVoxel")]
        private static bool SetVoxel(BlockEntityChisel __instance, Vec3i voxelPos, bool add, IPlayer byPlayer, byte materialId, ref bool __result)
        {
            PrismaticCursor cursor = IPlayerPatch.GetChiselCursor(byPlayer);
            CuboidWithMaterial cuboidWithMaterial;
            if (
                add &&
                BlockEntityChisel.ConstrainToAvailableMaterialQuantity &&
                __instance.AvailMaterialQuantities != null
            )
            {
                int availaleVoxels = __instance.AvailMaterialQuantities[materialId];
                cuboidWithMaterial = new CuboidWithMaterial();
                int requestedVoxels = 0;
                foreach (uint voxelCuboid in __instance.VoxelCuboids)
                {
                    // side-effect: .FromUint(..., cuboid) sets cuboid
                    BlockEntityMicroBlock.FromUint(voxelCuboid, cuboidWithMaterial);
                    if (cuboidWithMaterial.Material == materialId)
                    {
                        requestedVoxels += cuboidWithMaterial.SizeXYZ;
                    }
                }
                requestedVoxels += cursor.Volume;
                if (requestedVoxels > availaleVoxels)
                {
                    ((ICoreClientAPI)__instance.Api)?.TriggerIngameError(__instance, "outofmaterial", Lang.Get("Out of material, add more material to continue adding voxels"));
                    __result = false;
                    return false;
                }
            }

            __result = BlockEntityChiselPatch.SetVoxel(__instance, voxelPos, add, materialId, cursor);
            if (!__result)
            {
                return false;
            }

            if (__instance.Api?.Side == EnumAppSide.Client && !add)
            {
                // spawn particles
            }

            return false;
        }
        private static bool SetVoxel(BlockEntityMicroBlock __instance, Vec3i voxelPos, bool state, byte materialId, PrismaticCursor cursor)
        {
            BoolArray16x16x16 voxels;
            byte[,,] materials;
            __instance.ConvertToVoxels(out voxels, out materials);
            bool success = false;

            Vec3i blockChange = new()
            {
                X = voxelPos.X + cursor.X,
                Y = voxelPos.Y + cursor.Y,
                Z = voxelPos.Z + cursor.Z
            };

            for (int activeX = voxelPos.X; activeX < blockChange.X; ++activeX)
            {
                for (int activeY = voxelPos.Y; activeY < blockChange.Y; ++activeY)
                {
                    for (int activeZ = voxelPos.Z; activeZ < blockChange.Z; ++activeZ)
                    {
                        if (activeX > 16 || activeY > 16 || activeZ > 16)
                        {
                            continue;
                        }

                        if (state)
                        {
                            success |= !voxels[activeX, activeY, activeZ] || materials[activeX, activeY, activeZ] != materialId;
                            voxels[activeX, activeY, activeZ] = true;
                            materials[activeX, activeY, activeZ] = materialId;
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

            Traverse.Create(__instance).Method("RebuildCuboidList", new object[2] { voxels, materials }).GetValue();
            __instance.Api.World.BlockAccessor.TriggerNeighbourBlockUpdate(__instance.Pos);

            return true;
        }
    }
}
