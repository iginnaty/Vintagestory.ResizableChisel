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
                case 2:
                    return VSSurvivalMod.Systems.ChiselModes.PrismaticChiselMode.CreateSquareSVG_2;
                case 4:
                    return VSSurvivalMod.Systems.ChiselModes.PrismaticChiselMode.CreateSquareSVG_4;
                case 8:
                    return VSSurvivalMod.Systems.ChiselModes.PrismaticChiselMode.CreateSquareSVG_8;
            }
        }

        public static void CreateSquareSVG(int size, Cairo.Context cr, int x, int y, float width, float height, double[] rgba)
        {
            Cairo.Pattern? pattern = null;
            Cairo.Matrix matrix = cr.Matrix;
            cr.Save();

            float iconWidth = 128.0f;
            float lineWidth = 16.0f / (float)size;
            float squareWidth = iconWidth * (1.0f - 1.0f / (4.0f * (float)size)) / (float)size;
            float iconScale = System.Math.Min(width / iconWidth, height / iconWidth);
            float coordinateOffset = 0.0f;

            matrix.Translate(
                (float)x + System.Math.Max(0.0f, (width - iconWidth * iconScale) / (float)size),
                (float)y + System.Math.Max(0.0f, (height - iconWidth * iconScale) / (float)size)
            );
            matrix.Scale(iconScale, iconScale);

            cr.Matrix = matrix;
            for (int xPosition = 0; xPosition < size; ++xPosition)
            {
                for (int yPosition = 0; yPosition < size; ++yPosition)
                {
                    coordinateOffset = (iconWidth - squareWidth * size) / 2.0f;
                    cr.Operator = Cairo.Operator.Over;
                    // Note: unsafe operation, no check for array size
                        pattern = new Cairo.SolidPattern(rgba[0], rgba[1], rgba[2], rgba[3]);
                        cr.SetSource(pattern);
                        cr.NewPath();
                            cr.MoveTo(
                                coordinateOffset + xPosition * squareWidth + lineWidth / 2.0f,
                                coordinateOffset + yPosition * squareWidth + lineWidth / 2.0f
                            );
                            cr.LineTo(
                                coordinateOffset + (1 + xPosition) * squareWidth - lineWidth / 2.0f,
                                coordinateOffset + yPosition * squareWidth + lineWidth / 2.0f
                            );
                            cr.LineTo(
                                coordinateOffset + (1 + xPosition) * squareWidth - lineWidth / 2.0f,
                                coordinateOffset + (1 + yPosition) * squareWidth - lineWidth / 2.0f
                            );
                            cr.LineTo(
                                coordinateOffset + xPosition * squareWidth + lineWidth / 2.0f,
                                coordinateOffset + (1 + yPosition) * squareWidth - lineWidth / 2.0f
                            );
                            cr.LineTo(
                                coordinateOffset + xPosition * squareWidth + lineWidth / 2.0f,
                                coordinateOffset + yPosition * squareWidth + lineWidth / 2.0f
                            );
                        cr.ClosePath();
                        cr.Tolerance = 0.1;
                        cr.Antialias = Cairo.Antialias.Default;
                        cr.FillRule = Cairo.FillRule.Winding;
                        cr.FillPreserve();
                    pattern?.Dispose();
                    cr.Operator = Cairo.Operator.Over;
                        cr.LineWidth = lineWidth;
                        cr.MiterLimit = lineWidth + 2.0f;
                        cr.LineCap = Cairo.LineCap.Butt;
                        cr.LineJoin = Cairo.LineJoin.Miter;
                        // Note: unsafe operation, no check for array size
                        pattern = new Cairo.SolidPattern(0, 0, 0, 0);
                        cr.SetSource(pattern);
                        cr.NewPath();
                            cr.MoveTo(coordinateOffset + xPosition * squareWidth, coordinateOffset + yPosition * squareWidth);
                            cr.LineTo(coordinateOffset + (1 + xPosition) * squareWidth, coordinateOffset + yPosition * squareWidth);
                            cr.LineTo(coordinateOffset + (1 + xPosition) * squareWidth, coordinateOffset + (1 + yPosition) * squareWidth);
                            cr.LineTo(coordinateOffset + xPosition * squareWidth, coordinateOffset + (1 + yPosition) * squareWidth);
                            cr.LineTo(coordinateOffset + xPosition * squareWidth, coordinateOffset + yPosition * squareWidth);
                        cr.ClosePath();
                        cr.Tolerance = 0.1;
                        cr.Antialias = Cairo.Antialias.Default;
                        cr.StrokePreserve();
                    pattern?.Dispose();
                }
            }
            cr.Restore();
        }

        public static void CreateSquareSVG_1(Cairo.Context cr, int x, int y, float width, float height, double[] rgba)
        {
            VSSurvivalMod.Systems.ChiselModes.PrismaticChiselMode.CreateSquareSVG(1, cr, x, y, width, height, rgba);
        }
        public static void CreateSquareSVG_2(Cairo.Context cr, int x, int y, float width, float height, double[] rgba)
        {
            VSSurvivalMod.Systems.ChiselModes.PrismaticChiselMode.CreateSquareSVG(2, cr, x, y, width, height, rgba);
        }
        public static void CreateSquareSVG_4(Cairo.Context cr, int x, int y, float width, float height, double[] rgba)
        {
            VSSurvivalMod.Systems.ChiselModes.PrismaticChiselMode.CreateSquareSVG(4, cr, x, y, width, height, rgba);
        }
        public static void CreateSquareSVG_8(Cairo.Context cr, int x, int y, float width, float height, double[] rgba)
        {
            VSSurvivalMod.Systems.ChiselModes.PrismaticChiselMode.CreateSquareSVG(8, cr, x, y, width, height, rgba);
        }
    }
}
