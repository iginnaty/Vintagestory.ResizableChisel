
using static ResizableChisel.Net.Packet;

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

        public static ResizableChisel.Net.Packet.Cursor FromChisel(ResizableChisel.Cursor.ChiselCursor cursor)
        {
            ResizableChisel.Net.Packet.Cursor packet = new()
            {
                Mode = (int)cursor.Mode,
                SizeX = cursor.Selection.X,
                SizeY = cursor.Selection.Y,
                SizeZ = cursor.Selection.Z,
                PositionX = cursor.Position.X,
                PositionY = cursor.Position.Y,
                PositionZ = cursor.Position.Z,
                AutoRotate = cursor.AutoRotate,
                SnapToGrid = cursor.SnapToGrid
            };

            return packet;
        }

        public static ResizableChisel.Cursor.ChiselCursor ToCursor(ResizableChisel.Net.Packet.Cursor packet)
        {
            ResizableChisel.Cursor.ChiselCursor cursor = new()
            {
                Selection = {
                    X = packet.SizeX,
                    Y = packet.SizeY,
                    Z = packet.SizeZ
                },
                Position =
                {
                    X = packet.PositionX,
                    Y = packet.PositionY,
                    Z = packet.PositionZ
                },
                Mode = (Vintagestory.API.Common.EnumChiselMode)packet.Mode,
                AutoRotate = packet.AutoRotate,
                SnapToGrid = packet.SnapToGrid
            };

            return cursor;
        }
    }
}
