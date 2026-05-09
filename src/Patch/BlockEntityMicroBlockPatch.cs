using ChiselCursorSize.ChiselSystem.Cursor;
using HarmonyLib;
using System;
using System.Collections.Generic;
using System.Text;
using Vintagestory.API.Common;
using Vintagestory.API.MathTools;
using Vintagestory.GameContent;

namespace ChiselCursorSize.Patch
{
    [HarmonyPatch(typeof(BlockEntityMicroBlock))]
    internal static class BlockEntityMicroBlockPatch
    {
        [HarmonyReversePatch(HarmonyReversePatchType.Original)]
        [HarmonyPatch(typeof(BlockEntityMicroBlock), "GetSelectionBoxes")]
        public static Cuboidf[] GetSelectionBoxes(BlockEntityChisel __instance, IBlockAccessor world, BlockPos pos, IPlayer? forPlayer) => throw new NotImplementedException("Reverse patch is a stub!");

        [HarmonyReversePatch(HarmonyReversePatchType.Original)]
        [HarmonyPatch(typeof(BlockEntityMicroBlock), "GetSelectionBoxes")]
        public static Cuboidf[] RegenSelectionBoxes(BlockEntityChisel __instance, IWorldAccessor worldForResolve, IPlayer? byPlayer) => throw new NotImplementedException("Reverse patch is a stub!");
    }
}
