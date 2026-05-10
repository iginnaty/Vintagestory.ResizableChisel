namespace ResizableChisel.Cursor
{
    public class ChiselSelection : ResizableChisel.Cursor.CuboidSelection
    {
        public static readonly ResizableChisel.Cursor.ChiselSelection Default = new()
        {
            X = 16,
            Y = 16,
            Z = 2
        };

        public bool AutoRotate { get; init; }
        public bool SnapToGrid { get; init; }

        public override int PackedSize
        {
            get
            {
                if (!this.SnapToGrid)
                {
                    return base.PackedSize | 0x1000;
                }
                return base.PackedSize;
            }
        }

        public ChiselSelection()
            : base(0, 0, 0)
        {

        }
        public ChiselSelection(int size)
            : base(size, size, size)
        {

        }
        public ChiselSelection(int xSize, int ySize, int zSize)
            : base(xSize, ySize, zSize)
        {

        }
    }
}
