namespace VSSurvivalMod.Systems.ChiselModes
{
    public class PrismaticChiselMode : VSSurvivalMod.Systems.ChiselModes.ChiselMode
    {
        protected int cubicSize;
        public override int ChiselSize => this.cubicSize;

        public PrismaticChiselMode(int size)
            : base()
        {
            this.cubicSize = size;
        }

        public override Vintagestory.API.Client.DrawSkillIconDelegate DrawAction(Vintagestory.API.Client.ICoreClientAPI capi)
        {
            switch (this.cubicSize)
            {
                default:
                case 1:
                    return VSSurvivalMod.Systems.ChiselModes.PrismaticChiselMode.CreateSquareSVG_1;
            }
        }

        public static void CreateSquareSVG(int size, Cairo.Context cr, int x, int y, float width, float height, double[] rgba)
        {
            Cairo.Pattern? pattern = null;
            Cairo.Matrix matrix = cr.Matrix;
            cr.Save();

            float iconWidth = 129.0f;
            float iconScale = System.Math.Min(width / iconWidth, height / iconWidth);

            matrix.Translate(
                (float)x + System.Math.Max(0.0f, (width - iconWidth * iconScale) / (float)size),
                (float)y + System.Math.Max(0.0f, (height - iconWidth * iconScale) / (float)size)
            );
            matrix.Scale(iconScale, iconScale);
        }

        public static void CreateSquareSVG_1(Cairo.Context cr, int x, int y, float width, float height, double[] rgba)
        {
            VSSurvivalMod.Systems.ChiselModes.PrismaticChiselMode.CreateSquareSVG(1, cr, x, y, width, height, rgba);
        }
    }
}
