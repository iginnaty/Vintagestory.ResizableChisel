namespace ChiselCursorSize.ChiselSystem.Cursor
{
    public class PrismaticCursor : Vintagestory.API.MathTools.Vec3i
    {
        public static int DefaultDimensionSize = 3;
        public int Volume => X * Y * Z;
        public int PackedData => ((X - 1) & 15) | ((Y - 1) & 15 << 4) | ((Z - 1) & 15 << 8);

        public PrismaticCursor()
            : base(PrismaticCursor.DefaultDimensionSize, PrismaticCursor.DefaultDimensionSize, PrismaticCursor.DefaultDimensionSize)
        {

        }

        public PrismaticCursor(int x, int y, int z)
            : base(x, y, z)
        {

        }
        public PrismaticCursor(int length)
            : base(length, length, length)
        {

        }

        public void Apply(Vintagestory.API.MathTools.Vec3i scale)
        {
            this.X *= scale.X;
            this.Y *= scale.Y;
            this.Z *= scale.Z;

            this.X &= 15;
            this.Y &= 15;
            this.Z &= 15;
        }

        public void UpdateAllIfLessThan(int lowerBound, int belowBoundValue)
        {
            this.X = this.X > lowerBound ? this.X : belowBoundValue;
            this.Y = this.Y > lowerBound ? this.Y : belowBoundValue;
            this.Z = this.Z > lowerBound ? this.Z : belowBoundValue;
        }
    }
}
