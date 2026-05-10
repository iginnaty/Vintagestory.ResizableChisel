
namespace ResizableChisel.Net
{
    public static class Packet {
        [ProtoBuf.ProtoContract]
        public class Cursor
        {
            [ProtoBuf.ProtoMember(1)]
            public int Mode { get; init; }

            [ProtoBuf.ProtoMember(2)]
            public int ID { get; init; }

            [ProtoBuf.ProtoMember(3)]
            public int SizeX { get; init; }

            [ProtoBuf.ProtoMember(4)]
            public int SizeY { get; init; }

            [ProtoBuf.ProtoMember(5)]
            public int SizeZ { get; init; }

            [ProtoBuf.ProtoMember(6)]
            public int PositionX { get; init; }

            [ProtoBuf.ProtoMember(7)]
            public int PositionY { get; init; }

            [ProtoBuf.ProtoMember(8)]
            public int PositionZ { get; init; }

            [ProtoBuf.ProtoMember(9)]
            public bool AutoRotate { get; init; }

            [ProtoBuf.ProtoMember(10)]
            public bool SnapToGrid { get; init; }
        }

        public static ResizableChisel.Net.Packet.Cursor FromChisel(
            ResizableChisel.Cursor.ChiselSelection selection,
            Vintagestory.API.MathTools.Vec3i position,
            int mode
        )
        {
            ResizableChisel.Net.Packet.Cursor packet = new()
            {
                Mode = mode,
                ID = 0,
                SizeX = selection.X,
                SizeY = selection.Y,
                SizeZ = selection.Z,
                PositionX = position.X,
                PositionY = position.Y,
                PositionZ = position.Z,
                AutoRotate = selection.AutoRotate,
                SnapToGrid = selection.SnapToGrid
            };

            return packet;
        }
    }
}
