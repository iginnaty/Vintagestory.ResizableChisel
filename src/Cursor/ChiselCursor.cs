namespace ResizableChisel.Cursor
{
    public class ChiselCursor
    {
        public ResizableChisel.Cursor.CuboidSelection Selection;
        public Vintagestory.API.MathTools.Vec3i Position;

        public bool AutoRotate { get; init; }
        public bool SnapToGrid { get; init; }

        public Vintagestory.API.Common.EnumChiselMode Mode;

        public ChiselCursor()
        {
            this.Selection = new(8, 8, 8);
            this.Position = new();
            this.Mode = Vintagestory.API.Common.EnumChiselMode.Cube1;
        }

        public override string ToString()
        {
            return
                $"Cursor:\n" +
                $"\tSelection: [ Width: {this.Selection.X}, Height: {this.Selection.Y}, Depth: {this.Selection.Z}, Packed: {this.Selection.PackedSize} ]\n" +
                $"\tPosition: [ x: {this.Position.X}, y: {this.Position.Y}, z: {this.Position.Y} ]\n" +
                $"\tFlags: [ AutoRotate: {this.AutoRotate}, SnapToGrid: {this.SnapToGrid}, Mode: {this.Mode} ]\n"
            ;
        }
    }
}
