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
    public class PrismaticChiselMode : VSSurvivalMod.Systems.ChiselModes.ChiselMode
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
    }
}
