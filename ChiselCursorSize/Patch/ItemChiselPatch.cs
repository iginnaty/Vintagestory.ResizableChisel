namespace ChiselCursorSize.Patch
{
    [HarmonyLib.HarmonyPatch(typeof(Vintagestory.GameContent.ItemChisel))]
    internal static class ItemChiselPatch
    {
        private static Vintagestory.API.Client.SkillItem CreateSkillItem(Vintagestory.API.Common.ICoreAPI api, Vintagestory.API.Common.AssetLocation code, string langKey, VSSurvivalMod.Systems.ChiselModes.ChiselMode mode, bool enabled = true, string iconCode = "")
        {
            Vintagestory.API.Client.SkillItem item = new Vintagestory.API.Client.SkillItem
            {
                Code = code,
                Name = Vintagestory.API.Config.Lang.Get(langKey, System.Array.Empty<object>()),
                Data = mode,
                Enabled = enabled
            };

            if (api is Vintagestory.API.Client.ICoreClientAPI)
            {
                if (iconCode == null)
                {
                    return item.WithIcon(
                       (Vintagestory.API.Client.ICoreClientAPI)api,
                        ((VSSurvivalMod.Systems.ChiselModes.ChiselMode)item.Data)
                            .DrawAction((Vintagestory.API.Client.ICoreClientAPI)api)
                    );
                }

                return item.WithIcon(
                    (Vintagestory.API.Client.ICoreClientAPI)api,
                    iconCode
                );
            }

            return item;
        }

        [HarmonyLib.HarmonyPrefix]
        [HarmonyLib.HarmonyPatch("OnLoaded")]
        private static bool OnLoaded(Vintagestory.GameContent.ItemChisel __instance, Vintagestory.API.Common.ICoreAPI api)
        {
            Vintagestory.API.Common.CollectibleBehavior[] behaviors = __instance.CollectibleBehaviors;
            for (uint behaviorIndex = 0; behaviorIndex < behaviors.Length; ++behaviorIndex)
            {
                behaviors[behaviorIndex].OnLoaded(api);
            }
            __instance.ToolModes = Vintagestory.API.Util.ObjectCacheUtil.GetOrCreate<Vintagestory.API.Client.SkillItem[]>(
                api,
                "chiselToolModes",
                (Vintagestory.API.Util.CreateCachableObjectDelegate<Vintagestory.API.Client.SkillItem[]>)(
                    () => (Vintagestory.API.Client.SkillItem[])(object)new Vintagestory.API.Client.SkillItem[1] {
                        CreateSkillItem(api, "1size", "1x1x1", new VSSurvivalMod.Systems.ChiselModes.OneByChiselMode())
                    }
                )
            );

            Vintagestory.API.Client.SkillItem addMaterial = new Vintagestory.API.Client.SkillItem
            {
                Code = "addmat",
                Name = Vintagestory.API.Config.Lang.Get("chisel-addmat", System.Array.Empty<object>()),
                Enabled = false
            };
            HarmonyLib.Traverse.Create(__instance).Field("addMatItem").SetValue(addMaterial);
            return false;
        }
    }
}
