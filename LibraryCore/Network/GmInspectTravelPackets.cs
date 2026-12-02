using System.Drawing;

namespace Library.Network
{
    public enum GmInspectTravelKind
    {
        PortalEntrance = 0,
        NpcNearby = 1,
        Destination = 2,
    }
}

namespace Library.Network.ClientPackets
{
    public sealed class GmInspectTravelRequest : Packet
    {
        public GmInspectTravelKind Kind { get; set; }
        // Source map for PortalEntrance/NpcNearby; destination map for Destination.
        public int MapIndex { get; set; }
        public int MovementIndex { get; set; }
        public int NpcIndex { get; set; }
        // Retained for wire compatibility; the server chooses a configured point.
        public Point Location { get; set; }
    }
}

namespace Library.Network.ServerPackets
{
    public sealed class GmInspectTravelResult : Packet
    {
        public GmInspectTravelResult() => ObserverPacket = false;

        public bool Allowed { get; set; }
        public bool Success { get; set; }
        public GmInspectTravelKind Kind { get; set; }
        public int MapIndex { get; set; }
        // On success, the actual staging position (never evidence of a crossing).
        public Point Location { get; set; }
        // May be DestinationStagedAdjacent on a successful direct positioning request.
        public string Reason { get; set; }
    }

    public sealed class GmInspectPortalCrossed : Packet
    {
        public GmInspectPortalCrossed() => ObserverPacket = false;

        // First movement edge taken by a real client move, even if it chains to another edge.
        public int MovementIndex { get; set; }
        public int SourceMapIndex { get; set; }
        public int SourceInstanceIndex { get; set; } = -1;
        public Point SourceLocation { get; set; }
        // Committed final landing after any chained movement edges.
        public int DestinationMapIndex { get; set; }
        public int DestinationInstanceIndex { get; set; } = -1;
        public Point DestinationLocation { get; set; }
    }
}
