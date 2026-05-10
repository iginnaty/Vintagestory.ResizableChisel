namespace ResizableChisel.Cursor
{
    public class CuboidSelection : Vintagestory.API.MathTools.Vec3i
    {
        public int Volume => this.X * this.Y * this.Z;
        public virtual int PackedSize => (
            ((this.X - 1) & 15) |
            ((this.Y - 1) & 15) << 5 |
            ((this.Z - 1) & 15) << 10
        );

        public int this[Vintagestory.API.MathTools.EnumAxis axis]
        {
            get
            {
                switch (axis)
                {
                    case Vintagestory.API.MathTools.EnumAxis.X:
                        return this.X;
                    case Vintagestory.API.MathTools.EnumAxis.Y:
                        return this.Y;
                    case Vintagestory.API.MathTools.EnumAxis.Z:
                        return this.Z;
                    default:
                        return 0;
                }
            }
        }

        public CuboidSelection()
            : base(0, 0, 0)
        {

        }
        public CuboidSelection(int size)
            : base(size, size, size)
        {

        }
        public CuboidSelection(int xSize, int ySize, int zSize)
            : base(xSize, ySize, zSize)
        {

        }
    }
}
