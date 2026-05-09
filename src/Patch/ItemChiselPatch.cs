using System;
using System.Linq;
using System.Net.Sockets;
using Vintagestory.API.Client;
using Vintagestory.API.Common;
using Vintagestory.API.Config;
using Vintagestory.API.Server;
using Vintagestory.API.Util;
using Vintagestory.GameContent;
using VSSurvivalMod.Systems.ChiselModes;

namespace ChiselCursorSize.ChiselSystem.Patch
{
    [HarmonyLib.HarmonyPatch(typeof(Vintagestory.GameContent.ItemChisel))]
    internal static class ItemChiselPatch
    {
        [HarmonyLib.HarmonyPrefix]
        [HarmonyLib.HarmonyPatch("OnLoaded")]
        private static bool OnLoaded(ItemChisel __instance, Vintagestory.API.Common.ICoreAPI api)
        {
            for (uint behaviorIndex = 0; behaviorIndex < __instance.CollectibleBehaviors.Length; ++behaviorIndex)
            {
                __instance.CollectibleBehaviors[behaviorIndex].OnLoaded(api);
            }

            __instance.ToolModes = ObjectCacheUtil.GetOrCreate<SkillItem[]>(
                api,
                "chiselToolModes",
                (CreateCachableObjectDelegate<SkillItem[]>)(
                    () => (SkillItem[])(object)new SkillItem[8]
                    {
                        CreateSkillItem("1size", Lang.Get("1x1x1"), (ChiselMode)new OneByChiselMode()),
                        CreateSkillItem("2size", Lang.Get("2x2x2"), (ChiselMode)new TwoByChiselMode()),
                        CreateSkillItem("4size", Lang.Get("4x4x4"), (ChiselMode)new FourByChiselMode()),
                        CreateSkillItem("8size", Lang.Get("8x8x8"), (ChiselMode)new EightByChiselModeData()),
                        CreateSkillItem("resizable", Lang.Get("chiselcursorsize:ui-action-label"), (ChiselMode)new ChiselCursorSize.Patch.CustomSizeChiselMode()),
                        CreateSkillItem("rotate", Lang.Get("Rotate"), (ChiselMode)new RotateChiselMode()),
                        CreateSkillItem("flip", Lang.Get("Flip"), (ChiselMode)new FlipChiselMode()),
                        CreateSkillItem("rename", Lang.Get("Set name"), (ChiselMode)new RenameChiselMode())
                    }
                )
            );

            SkillItem addMaterial = new()
            {
                Code = new AssetLocation("addmat"),
                Name = Lang.Get("chisel-addmat"),
                Enabled = false
            };
            if (api is ICoreClientAPI)
            {
                addMaterial.WithIcon((ICoreClientAPI)api, "plus");
            }
            HarmonyLib.Traverse.Create(__instance).Field("addMatItem").SetValue(addMaterial);

            return false;
            SkillItem CreateSkillItem(string actionCode, string actionName, ChiselMode selectMode, string letterIcon = "", bool enabled = true)
            {
                SkillItem action = new()
                {
                    Code = new AssetLocation(actionCode),
                    Name = actionName,
                    Data = selectMode,
                    Enabled = enabled
                };

                if (!(api is ICoreClientAPI))
                {
                    return action;
                }
                else if (letterIcon != "")
                {
                    return action.WithLetterIcon((ICoreClientAPI)api, letterIcon);
                }
                else
                {
                    return action.WithIcon((ICoreClientAPI)api, ((ChiselMode)action.Data).DrawAction((ICoreClientAPI)api));
                }
            }
        }
    }
}
