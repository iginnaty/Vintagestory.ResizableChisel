using HarmonyLib;
using System;
using System.Collections.Generic;
using System.Text;
using Vintagestory.API.Common;
using Vintagestory.GameContent;

namespace ChiselCursorSize.Patch
{
    [HarmonyPatch(typeof(Vintagestory.API.Common.IPlayer))]
    internal static class IPlayerPatch
    {
        public static ChiselSystem.Cursor.PrismaticCursor GetChiselCursor(Vintagestory.API.Common.IPlayer __instance)
        {
            ItemStack? heldItem = __instance.InventoryManager?.ActiveHotbarSlot?.Itemstack;
            ChiselSystem.Cursor.PrismaticCursor cursorSize = new()
            {
                X = heldItem?.Attributes.TryGetInt("chiselcursorsize-cursorsize-x") ?? ChiselSystem.Cursor.PrismaticCursor.DefaultDimensionSize,
                Y = heldItem?.Attributes.TryGetInt("chiselcursorsize-cursorsize-y") ?? ChiselSystem.Cursor.PrismaticCursor.DefaultDimensionSize,
                Z = heldItem?.Attributes.TryGetInt("chiselcursorsize-cursorsize-z") ?? ChiselSystem.Cursor.PrismaticCursor.DefaultDimensionSize
            };
            return cursorSize;
        }
    }
}
