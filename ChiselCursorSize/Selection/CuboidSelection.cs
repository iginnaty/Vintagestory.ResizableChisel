namespace ChiselCursorSize.Selection
{
    public class CuboidSelection : Vintagestory.API.MathTools.Vec3i
    {
        public int Volume => X * Y * Z;
        public CuboidSelection(int sizeX, int sizeY, int sizeZ)
            : base(sizeX, sizeY, sizeZ)
        {
        }
    }
}
