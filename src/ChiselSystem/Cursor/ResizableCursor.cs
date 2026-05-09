namespace ChiselCursorSize.ChiselSystem.Cursor
{
    public class ResizableCursor : Vintagestory.API.MathTools.Vec3i
    {
        public int Volume => X * Y * Z;

        public ResizableCursor()
            : base(0, 0, 0)
        {

        }
        public ResizableCursor(int x, int y, int z)
            : base(x, y, z)
        {

        }

        public void Apply(Vintagestory.API.MathTools.Vec3i scale)
        {
            this.X *= scale.X;
            this.Y *= scale.Y;
            this.Z *= scale.Z;
        }
    }
}
