namespace ResizableChisel.Patch
{
    [HarmonyLib.HarmonyPatch(typeof(Vintagestory.GameContent.ItemChisel))]
    internal static class ItemChiselPatch
    {
        [HarmonyLib.HarmonyPrefix]
        [HarmonyLib.HarmonyPatch("OnLoaded")]
        private static bool OnLoaded(Vintagestory.GameContent.ItemChisel __instance, Vintagestory.API.Common.ICoreAPI api)
        {
            for (int behaviorIndex = 0; behaviorIndex < __instance.CollectibleBehaviors.Length; ++behaviorIndex)
            {
                __instance.CollectibleBehaviors[behaviorIndex].OnLoaded(api);
            }

            __instance.ToolModes = Vintagestory.API.Util.ObjectCacheUtil.GetOrCreate<Vintagestory.API.Client.SkillItem[]>(
                api,
                "chiselToolModes",
                (Vintagestory.API.Util.CreateCachableObjectDelegate<Vintagestory.API.Client.SkillItem[]>)(
                    () => new Vintagestory.API.Client.SkillItem[]
                    {
                        ResizableChisel.Patch.ItemChiselPatch.CreateToolMode(api, "1size", "game:1x1x1", new VSSurvivalMod.Systems.ChiselModes.PrismaticChiselMode(1)),
                        ResizableChisel.Patch.ItemChiselPatch.CreateToolMode(api, "2size", "game:2x2x2", new VSSurvivalMod.Systems.ChiselModes.PrismaticChiselMode(2)),
                        ResizableChisel.Patch.ItemChiselPatch.CreateToolMode(api, "4size", "game:4x4x4", new VSSurvivalMod.Systems.ChiselModes.PrismaticChiselMode(4)),
                        ResizableChisel.Patch.ItemChiselPatch.CreateToolMode(api, "8size", "game:8x8x8", new VSSurvivalMod.Systems.ChiselModes.PrismaticChiselMode(8)),
                        ResizableChisel.Patch.ItemChiselPatch.CreateToolMode(api, "resizable", ResizableChisel.Mod.Key + ":skill-resizable", new VSSurvivalMod.Systems.ChiselModes.TwoByChiselMode()),
                        ResizableChisel.Patch.ItemChiselPatch.CreateToolMode(api, "rotate", "game:Rotate", new VSSurvivalMod.Systems.ChiselModes.RotateChiselMode()),
                        ResizableChisel.Patch.ItemChiselPatch.CreateToolMode(api, "flip", "game:Flip", new VSSurvivalMod.Systems.ChiselModes.FlipChiselMode()),
                        ResizableChisel.Patch.ItemChiselPatch.CreateToolMode(api, "rename", "game:Set name", new VSSurvivalMod.Systems.ChiselModes.RenameChiselMode())
                    }
                )
            );
            Vintagestory.API.Client.SkillItem addMaterial = new Vintagestory.API.Client.SkillItem()
            {
                Code = "addmat",
                Name = Vintagestory.API.Config.Lang.Get("game:chisel-addmat"),
                Enabled = false
            };
            if (api is Vintagestory.API.Client.ICoreClientAPI) {
                addMaterial.WithIcon((Vintagestory.API.Client.ICoreClientAPI)api, "plus");
            }
            HarmonyLib.Traverse.Create(__instance).Field("addMatItem").SetValue(addMaterial);

            return false;
        }

        private static Vintagestory.API.Client.SkillItem CreateToolMode(Vintagestory.API.Common.ICoreAPI api, string skillCode, string internalName, VSSurvivalMod.Systems.ChiselModes.ChiselMode toolMode)
        {
            Vintagestory.API.Client.SkillItem skill = new()
            {
                Code = skillCode,
                Name = Vintagestory.API.Config.Lang.Get(internalName),
                Data = toolMode,
                Enabled = true
            };

            if (!(api is Vintagestory.API.Client.ICoreClientAPI))
            {
                return skill;
            }

            Vintagestory.API.Client.ICoreClientAPI clientAPI = (Vintagestory.API.Client.ICoreClientAPI)api;
            skill.WithIcon(clientAPI, toolMode.DrawAction(clientAPI));

            return skill;
        }
    }
}
