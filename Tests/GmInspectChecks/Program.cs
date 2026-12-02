using System.Collections.Concurrent;
using System.Drawing;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.Loader;
using Library;
using Library.Network;
using Library.SystemModels;
using MirDB;
using Server.DBModels;
using Server.Envir;
using Server.Models;
using C = Library.Network.ClientPackets;
using S = Library.Network.ServerPackets;

var probe = new C.SelectLanguage { Language = GmInspectProtocol.Probe };

if (args.Length == 1)
{
    var baseline = new AssemblyLoadContext("legacy").LoadFromAssemblyPath(Path.GetFullPath(args[0]));
    var packet = baseline.GetType(typeof(Packet).FullName, throwOnError: true);
    var table = (System.Collections.IList)packet.GetField("Packets", BindingFlags.Static | BindingFlags.NonPublic).GetValue(null);
    var updatedTable = (System.Collections.IList)typeof(Packet).GetField("Packets", BindingFlags.Static | BindingFlags.NonPublic).GetValue(null);
    for (int id = 0; id < table.Count; id++)
        Check(((Type)table[id]).FullName == ((Type)updatedTable[id]).FullName, $"legacy opcode {id} unchanged");
    Type[] extensions = [typeof(C.GmInspectRequest), typeof(S.GmInspectResult), typeof(C.GmInspectTravelRequest),
        typeof(S.GmInspectTravelResult), typeof(S.GmInspectPortalCrossed)];
    int legacyCount = updatedTable.Count - extensions.Length;
    Check(table.Count == legacyCount || table.Count == legacyCount + 2, "baseline is pre-inspection or V1-only");
    Check(updatedTable.Cast<Type>().Skip(legacyCount).SequenceEqual(extensions), "inspection IDs appended in wire order");

    // Both probe frames must decode through the old library (even if they are ignored by its server).
    foreach (string language in new[] { GmInspectProtocol.Probe, GmInspectProtocol.TravelProbe })
    {
        var parameters = new object[] { new C.SelectLanguage { Language = language }.GetPacketBytes(), null };
        var decoded = packet.GetMethod("ReceivePacket", new[] { typeof(byte[]), typeof(byte[]).MakeByRefType() }).Invoke(null, parameters);
        Check(decoded.GetType().FullName == typeof(C.SelectLanguage).FullName && ((byte[])parameters[1]).Length == 0 &&
            (string)decoded.GetType().GetProperty("Language").GetValue(decoded) == language, "legacy probe decoding");
    }
    if (table.Count > legacyCount)
    {
        var parameters = new object[] { new S.GmInspectResult { MapIndex = GmInspectProtocol.TravelProbeMapIndex, Allowed = true }.GetPacketBytes(), null };
        var decoded = packet.GetMethod("ReceivePacket", [typeof(byte[]), typeof(byte[]).MakeByRefType()]).Invoke(null, parameters);
        Check(decoded.GetType().FullName == typeof(S.GmInspectResult).FullName && ((byte[])parameters[1]).Length == 0 &&
            (int)decoded.GetType().GetProperty("MapIndex").GetValue(decoded) == -2 &&
            (bool)decoded.GetType().GetProperty("Allowed").GetValue(decoded), "V1 decoder accepts travel capability");
    }
    Console.WriteLine($"PASS: {table.Count} baseline opcodes unchanged; baseline library decodes capability handshake");
}

var request = RoundTrip(new C.GmInspectRequest { MapIndex = 123 });
Check(request.MapIndex == 123, "request map ID round-trip");

// Empty data root + in-memory definitions. Never open or save live databases.
string root = Path.GetFullPath(Path.Combine(".artifacts", "gm-inspect-fixture-" + Guid.NewGuid().ToString("N")));
try
{
    var session = new Session(SessionMode.None, root + Path.DirectorySeparatorChar);
    session.Initialize(typeof(MapInfo).Assembly, typeof(AccountInfo).Assembly);
    SEnvir.Session = session;
    SEnvir.MapInfoList = session.GetCollection<MapInfo>();
    SEnvir.MovementInfoList = session.GetCollection<MovementInfo>();
    SEnvir.NPCInfoList = session.GetCollection<NPCInfo>();
    SEnvir.MilestoneInfoList = session.GetCollection<MilestoneInfo>();
    SEnvir.UserMilestoneLogList = session.GetCollection<UserMilestoneLog>();
    SEnvir.PlayerEventInfoTriggerList = session.GetCollection<PlayerEventTrigger>();
    SEnvir.BuffInfoList = session.GetCollection<BuffInfo>();
    SEnvir.Random = new Random(42);
    var version = Create<SystemDatabaseInfo>();
    version.Name = Session.SystemDatabaseInfoName;
    version.Version = "2026.11.26.1";

    MapInfo source = SEnvir.MapInfoList.CreateNewObject();
    source.Description = "Source";
    source.FileName = "source";
    MapInfo target = SEnvir.MapInfoList.CreateNewObject();
    target.Description = "Destination";
    target.FileName = "dest";
    target.MinimumLevel = 12;
    target.MaximumLevel = 34;
    target.RequiredClass = RequiredClass.Taoist;
    MapInfo cold = SEnvir.MapInfoList.CreateNewObject();
    cold.FileName = "unloaded";

    Point origin = new(1, 1), blocked = new(0, 1), outside = new(2, 1), npcLive = new(0, 0);
    MapRegion sourceRegion = Region(source, origin);
    MapRegion targetRegion = Region(target, origin, blocked, outside);
    var movement = Create<MovementInfo>();
    movement.SourceRegion = sourceRegion;
    movement.DestinationRegion = targetRegion;
    movement.NeedHole = true;
    movement.NeedItem = Create<ItemInfo>();
    movement.NeedItem.ItemName = "Gate Key";
    movement.NeedSpawn = Create<RespawnInfo>();
    movement.NeedInstance = Create<InstanceInfo>();
    movement.NeedInstance.Name = "Instance Gate";
    movement.Effect = MovementEffect.SpecialRepair;
    var coldMovement = Create<MovementInfo>();
    coldMovement.SourceRegion = sourceRegion;
    coldMovement.DestinationRegion = Region(cold, blocked);

    var npc = Create<NPCInfo>();
    npc.NPCName = "Clerk";
    npc.Region = sourceRegion;
    npc.EntryPage = Create<NPCPage>();
    npc.EntryPage.Description = "Welcome";
    npc.EntryPage.Say = "Hello";
    var shop = Create<NPCPage>();
    shop.Say = "Buy and sell";
    shop.DialogType = NPCDialogType.BuySell;
    Link(npc.EntryPage, shop);
    Link(shop, npc.EntryPage); // Cycle.
    var store = Create<NPCAction>();
    store.Page = npc.EntryPage;
    store.ActionType = NPCActionType.Storage;
    var unconfiguredTeleport = Create<NPCAction>();
    unconfiguredTeleport.Page = npc.EntryPage;
    unconfiguredTeleport.ActionType = NPCActionType.Teleport;
    var unknownNpc = Create<NPCInfo>();
    unknownNpc.NPCName = "Teleport Shop"; // Names are not service evidence.
    unknownNpc.Region = sourceRegion;

    var maps = (Dictionary<MapInfo, Map>)typeof(SEnvir).GetField("Maps", BindingFlags.Static | BindingFlags.NonPublic).GetValue(null);
    Point sourceStaging = new(1, 0), destStaging = new(0, 0);
    Map runtimeSource = LoadedMap(source, origin, npcLive, sourceStaging);
    Map runtimeTarget = LoadedMap(target, origin, destStaging);
    maps.Add(source, runtimeSource);
    maps.Add(target, runtimeTarget);
    runtimeSource.GetCell(origin).Movements = [movement];
    runtimeSource.NPCs.Add(new NPCObject { NPCInfo = npc, CurrentLocation = npcLive, CurrentMap = runtimeSource, Spawned = true });

    SEnvir.Now = new DateTime(2026, 11, 26);
    Config.TestServer = true;
    var connection = NewConnection();
    var observer = NewConnection();
    connection.Observers.Add(observer);
    var account = Create<AccountInfo>();
    var character = Create<CharacterInfo>();
    character.Account = account;
    connection.Account = account;
    account.Connection = connection;
    var player = (PlayerObject)RuntimeHelpers.GetUninitializedObject(typeof(PlayerObject));
    player.Character = character;
    character.Player = player;
    player.Connection = connection;
    connection.Player = player;
    connection.Stage = GameStage.Game;
    var query = new C.GmInspectRequest { MapIndex = source.Index };

    connection.Process(query);
    Check(connection.SendList.IsEmpty, "no result sent without opt-in");
    ExpectDenied(Probe(), "AdminRequired");
    ExpectDenied(Query(query), "AdminRequired");
    account.Admin = true;
    connection.Stage = GameStage.Observer;
    ExpectDenied(Probe(), "NotInGame");
    connection.Stage = GameStage.Game;
    Config.TestServer = false;
    ExpectDenied(Probe(), "TestServerRequired");
    Config.TestServer = true;
    Check(Probe().Allowed, "permanent admin authorized");
    account.Admin = false;
    account.TempAdmin = true;
    S.GmInspectResult capability = Probe();
    Check(capability.Allowed && capability.MapIndex == GmInspectProtocol.ProbeMapIndex && capability.Ports.Count == 0 && capability.Npcs.Count == 0 &&
        capability.SystemDatabaseVersion == version.Version, "temp admin receives data-free capability and loaded DB version");
    connection.Process(probe);
    Check(connection.SendList.IsEmpty, "probe response rate bounded");
    connection.Process(new C.GmInspectRequest { MapIndex = GmInspectProtocol.ProbeMapIndex });
    Check(connection.SendList.IsEmpty, "query cannot generate a capability response");

    S.GmInspectResult result = Query(query);
    Check(result.Allowed && result.MapIndex == source.Index && result.MapName == source.Description && result.MapFileName == source.FileName &&
        result.Reason == "" && !result.Truncated, "authorized selected-map wire response");
    GmInspectPort port = result.Ports.Single(x => x.MovementIndex == movement.Index);
    Check(port.SourcePoints.SequenceEqual(new[] { origin }) && port.DestinationMapIndex == target.Index && port.DestinationMapFileName == target.FileName &&
        port.Destinations.Select(x => x.Location).SequenceEqual(targetRegion.PointRegion), "portal wire positions in both directions of the row");
    Check(port.MinimumLevel == 12 && port.MaximumLevel == 34 && port.RequiredClass == RequiredClass.Taoist && port.NeedHole &&
        port.NeedItem == "Gate Key" && port.NeedSpawnIndex == movement.NeedSpawn.Index && port.NeedInstance == "Instance Gate" &&
        port.Effect == MovementEffect.SpecialRepair, "portal wire gates and effect");
    Check(port.Reason == "BlockedTerrain" && port.Destinations.Select(x => x.Reason).SequenceEqual(new[] { "", "BlockedTerrain", "OutOfBounds" }), "terrain classified per coordinate");
    Check(result.Ports.Single(x => x.MovementIndex == coldMovement.Index).Destinations.Single().Reason == "TerrainUnknown" &&
        !maps.ContainsKey(cold) && targetRegion.PointList == null, "read-only inspection neither loads maps nor changes regions");
    GmInspectNpc row = result.Npcs.Single(x => x.NpcIndex == npc.Index);
    Check(row.HasLocation && row.IsSpawned && row.Location == npcLive && row.EntryPageIndex == npc.EntryPage.Index && row.EntryPage == "Welcome" &&
        row.Services.SequenceEqual(new[] { "BuySell", "Storage" }), "live NPC coordinate and evidenced service tags");
    GmInspectNpc fallback = result.Npcs.Single(x => x.NpcIndex == unknownNpc.Index);
    Check(fallback.HasLocation && !fallback.IsSpawned && fallback.Location == origin && fallback.Services.Count == 0 && fallback.EntryPageIndex == -1,
        "configured NPC fallback does not guess services");

    connection.Process(query);
    Check(connection.SendList.IsEmpty, "query rate bounded after success");
    account.TempAdmin = false;
    ExpectDenied(Query(query), "AdminRequired");
    connection.Process(query);
    Check(connection.SendList.IsEmpty, "query rate bounded after denial");
    account.Admin = true;
    var missing = Query(new C.GmInspectRequest { MapIndex = int.MaxValue });
    Check(missing.Allowed && missing.Reason == "MapNotFound" && missing.Ports.Count == 0 && missing.Npcs.Count == 0, "unknown map is not an authorization failure");
    Check(observer.SendList.IsEmpty, "observers never receive inspection data");

    // A V1-only peer must never receive a travel extension packet.
    var travel = new C.GmInspectTravelRequest
    {
        Kind = GmInspectTravelKind.PortalEntrance, MapIndex = source.Index, MovementIndex = movement.Index,
        Location = new Point(int.MaxValue, int.MinValue), // Not an authority for positioning.
    };
    SEnvir.Now = SEnvir.Now.AddMilliseconds(500);
    connection.Process(RoundTrip(travel));
    Check(connection.SendList.IsEmpty, "V1 probe does not opt in to travel packets");
    var travelProbe = new C.SelectLanguage { Language = GmInspectProtocol.TravelProbe };
    account.Admin = false;
    connection.Process(RoundTrip(travelProbe));
    ExpectDenied(Result(), "AdminRequired");
    connection.Process(RoundTrip(travel));
    Check(connection.SendList.IsEmpty, "denied probe does not arm travel packets");
    account.Admin = true;
    SEnvir.Now = SEnvir.Now.AddMilliseconds(500);
    connection.Process(RoundTrip(travelProbe));
    var travelCapability = Result();
    Check(travelCapability.MapIndex == GmInspectProtocol.TravelProbeMapIndex && travelCapability.Allowed &&
        travelCapability.Ports.Count == 0 && travelCapability.Npcs.Count == 0, "travel capability uses a data-free V1 result");
    connection.Process(travelProbe);
    connection.Process(new C.GmInspectRequest { MapIndex = GmInspectProtocol.TravelProbeMapIndex });
    Check(connection.SendList.IsEmpty, "travel probe is rate bounded and cannot be generated by a query");

    ExpectTravelFailure(travel, "InvalidPlayerState", allowed: true);
    player.Buffs = [];
    player.Stats = new Stats();
    player.SpellList = [];
    player.PoisonList = [];
    player.ActionList = [];
    player.SeenByPlayers = [player];
    player.NearByPlayers = [player];
    player.DataSeenByPlayers = [];
    player.VisibleObjects = [player];
    player.VisibleDataObjects = [];
    player.NearByObjects = [player];
    player.CurrentCell = runtimeTarget.GetCell(destStaging);
    player.Spawned = true;

    account.Admin = false;
    ExpectTravelFailure(travel, "AdminRequired", allowed: false);
    account.TempAdmin = true;
    Config.TestServer = false;
    ExpectTravelFailure(travel, "TestServerRequired", allowed: false);
    Config.TestServer = true;
    connection.Stage = GameStage.Observer;
    ExpectTravelFailure(travel, "NotInGame", allowed: false);
    connection.Stage = GameStage.Game;
    player.Connection = observer;
    ExpectTravelFailure(travel, "AdminRequired", allowed: false);
    player.Connection = connection;
    player.Fishing = true;
    ExpectTravelFailure(travel, "InvalidPlayerState", allowed: true);
    player.Fishing = false;

    travel.Kind = (GmInspectTravelKind)99;
    ExpectTravelFailure(travel, "InvalidTravelKind", allowed: true);
    travel.Kind = GmInspectTravelKind.PortalEntrance;
    travel.MovementIndex = -1;
    ExpectTravelFailure(travel, "MovementNotFound", allowed: true);
    travel.MovementIndex = movement.Index;
    travel.MapIndex = target.Index;
    ExpectTravelFailure(travel, "MapMismatch", allowed: true);
    travel.MapIndex = source.Index;
    runtimeSource.GetCell(sourceStaging).QuestTasks = [Create<QuestTask>()];
    runtimeSource.GetCell(npcLive).Objects = [runtimeSource.NPCs.First(x => x.NPCInfo == npc)];
    ExpectTravelFailure(travel, "NoSafeStagingCell", allowed: true);
    runtimeSource.GetCell(sourceStaging).QuestTasks = null;
    ExpectPositioned(travel, runtimeSource, sourceStaging);

    travel.Kind = GmInspectTravelKind.NpcNearby;
    travel.NpcIndex = unknownNpc.Index;
    ExpectTravelFailure(travel, "NpcNotSpawned", allowed: true);
    travel.NpcIndex = npc.Index;
    ExpectPositioned(travel, runtimeSource, sourceStaging); // NPC at (0,0), not the region's portal tile.
    connection.Process(travel);
    Check(connection.SendList.IsEmpty, "travel requests are rate bounded");

    travel.Kind = GmInspectTravelKind.Destination;
    ExpectTravelFailure(travel, "MapMismatch", allowed: true);
    travel.MapIndex = target.Index;
    ExpectTravelFailure(travel, "InstanceTravelUnavailable", allowed: true);
    movement.NeedInstance = null;
    targetRegion.PointList = [blocked, outside];
    ExpectTravelFailure(travel, "InvalidTargetTerrain", allowed: true);
    targetRegion.PointList = [origin];
    ExpectPositioned(travel, runtimeTarget, origin);
    connection.Process(new C.Move { Direction = MirDirection.UpLeft, Distance = 1 });
    Check(player.CurrentCell == runtimeTarget.GetCell(destStaging) &&
        !connection.SendList.ToArray().OfType<S.GmInspectPortalCrossed>().Any(), "ordinary walking produces no notice");
    connection.SendList.Clear();
    runtimeTarget.GetCell(origin).Movements = [coldMovement];
    ExpectPositioned(travel, runtimeTarget, destStaging, "DestinationStagedAdjacent");
    runtimeTarget.GetCell(origin).Movements = null;

    travel.Kind = GmInspectTravelKind.PortalEntrance;
    travel.MapIndex = source.Index;
    ExpectPositioned(travel, runtimeSource, sourceStaging);
    movement.NeedItem = null;
    movement.NeedSpawn = null;
    movement.Effect = default;
    target.RequiredClass = RequiredClass.None;
    connection.Process(new C.Move { Direction = MirDirection.Down, Distance = 1 });
    Check(player.CurrentMap == runtimeSource && player.CurrentCell == runtimeSource.GetCell(origin) &&
        !connection.SendList.ToArray().OfType<S.GmInspectPortalCrossed>().Any(), "gate denial doesn't acknowledge traversal");
    connection.SendList.Clear();
    ExpectPositioned(travel, runtimeSource, sourceStaging);
    movement.NeedHole = false;
    connection.Process(new C.Move { Direction = MirDirection.Down, Distance = 0 });
    Check(!connection.SendList.ToArray().OfType<S.GmInspectPortalCrossed>().Any(), "rejected move doesn't acknowledge traversal");
    connection.SendList.Clear();

    player.ActionTime = SEnvir.Now.AddMilliseconds(500);
    connection.Process(RoundTrip(new C.Move { Direction = MirDirection.Down, Distance = 1 }));
    Check(player.PacketWaiting && connection.SendList.IsEmpty, "queued client move does not acknowledge early");
    SEnvir.Now = player.ActionTime;
    player.ProcessAction(player.ActionList.Single());
    player.ActionList.Clear();
    var crossing = connection.SendList.ToArray().OfType<S.GmInspectPortalCrossed>().Single();
    Check(!crossing.ObserverPacket && !observer.SendList.ToArray().OfType<S.GmInspectPortalCrossed>().Any(), "crossing notice is private");
    crossing = RoundTrip(crossing);
    Check(crossing.MovementIndex == movement.Index && crossing.SourceMapIndex == source.Index && crossing.SourceLocation == origin &&
        crossing.SourceInstanceIndex == -1 && crossing.DestinationInstanceIndex == -1 && crossing.DestinationMapIndex == target.Index &&
        crossing.DestinationLocation == origin && player.CurrentMap == runtimeTarget && player.CurrentLocation == origin,
        "real deferred C.Move acknowledges the actual edge and committed landing");
    connection.SendList.Clear();

    ExpectPositioned(travel, runtimeSource, sourceStaging);
    player.Move(MirDirection.Down, 1);
    Check(player.CurrentMap == runtimeTarget && !connection.SendList.ToArray().OfType<S.GmInspectPortalCrossed>().Any(),
        "server-driven movement is not client traversal evidence");
    connection.SendList.Clear();

    ExpectPositioned(travel, runtimeSource, sourceStaging);
    account.TempAdmin = false;
    target.MinimumLevel = 0;
    connection.Process(new C.Move { Direction = MirDirection.Down, Distance = 1 });
    Check(player.CurrentMap == runtimeTarget && !connection.SendList.ToArray().OfType<S.GmInspectPortalCrossed>().Any(),
        "ordinary traversal still works after permission changes but emits no inspection notice");
    connection.SendList.Clear();
    Console.WriteLine("PASS: travel negotiation, permission, safe positioning, and private real-move acknowledgement");

    account.Admin = true;
    targetRegion.PointList = null;
    targetRegion.PointRegion = Enumerable.Repeat(origin, 65).ToArray();
    var capped = Query(query);
    Check(capped.Truncated && capped.Ports.Single(x => x.MovementIndex == movement.Index).Destinations.Count == 64, "oversized coordinate region is capped and reported");
    Check(!Directory.EnumerateFiles(root, "*.db", SearchOption.AllDirectories).Any(), "no saves written by fixture or inspection");
    Console.WriteLine("PASS: inspection authorization, rate limiting, observer privacy, portal and NPC wire round-trips, truncation and read-only behavior");

    T Create<T>() where T : DBObject, new() => session.GetCollection<T>().CreateNewObject();

    MapRegion Region(MapInfo map, params Point[] points)
    {
        var region = Create<MapRegion>();
        region.Map = map;
        region.PointRegion = points;
        return region;
    }

    void Link(NPCPage from, NPCPage to)
    {
        var button = Create<NPCButton>();
        button.Page = from;
        button.DestinationPage = to;
    }

    S.GmInspectResult Probe()
    {
        SEnvir.Now = SEnvir.Now.AddMilliseconds(500);
        connection.Process(RoundTrip(probe));
        return Result();
    }

    S.GmInspectResult Query(C.GmInspectRequest packet)
    {
        SEnvir.Now = SEnvir.Now.AddMilliseconds(500);
        connection.Process(RoundTrip(packet));
        return Result();
    }

    S.GmInspectTravelResult Travel(C.GmInspectTravelRequest packet)
    {
        SEnvir.Now = SEnvir.Now.AddMilliseconds(500);
        if (SEnvir.Now < player.MoveTime) SEnvir.Now = player.MoveTime;
        connection.Process(RoundTrip(packet));
        var sent = connection.SendList.ToArray();
        connection.SendList.Clear();
        var positioned = sent.OfType<S.GmInspectTravelResult>().Single();
        Check(!positioned.ObserverPacket && !sent.OfType<S.GmInspectPortalCrossed>().Any() &&
            !observer.SendList.ToArray().OfType<S.GmInspectTravelResult>().Any(), "private positioning reply is not crossing evidence");
        return RoundTrip(positioned);
    }

    void ExpectTravelFailure(C.GmInspectTravelRequest packet, string reason, bool allowed)
    {
        Cell before = player.CurrentCell;
        var reply = Travel(packet);
        Check(reply.Allowed == allowed && !reply.Success && reply.Reason == reason && player.CurrentCell == before,
            $"travel rejects without moving: {reason} (received {reply.Reason})");
    }

    void ExpectPositioned(C.GmInspectTravelRequest packet, Map expectedMap, Point expectedLocation, string reason = "")
    {
        var reply = Travel(packet);
        Check(reply.Allowed && reply.Success && reply.MapIndex == expectedMap.Info.Index && reply.Location == expectedLocation &&
            reply.Reason == reason && player.CurrentMap == expectedMap && player.CurrentCell == expectedMap.GetCell(expectedLocation) &&
            player.CurrentLocation == expectedLocation, $"{packet.Kind} commits expected position (received {reply.Reason} at {reply.Location})");
    }

    S.GmInspectResult Result()
    {
        Check(connection.SendList.TryDequeue(out Packet reply) && reply is S.GmInspectResult && !reply.ObserverPacket &&
            connection.SendList.IsEmpty, "one private reply");
        return RoundTrip((S.GmInspectResult)reply);
    }
}
finally
{
    if (Directory.Exists(root)) Directory.Delete(root, recursive: true);
}

static void ExpectDenied(S.GmInspectResult result, string reason) =>
    Check(!result.Allowed && result.Reason == reason && result.Ports.Count == 0 && result.Npcs.Count == 0 && result.SystemDatabaseVersion == "", reason);

static T RoundTrip<T>(T original) where T : Packet
{
    var decoded = Packet.ReceivePacket(original.GetPacketBytes(), out byte[] extra);
    Check(decoded is T && extra.Length == 0, $"round trip {typeof(T).Name}");
    return (T)decoded;
}

static SConnection NewConnection()
{
    // Use the real handler and enqueue without a live socket or character login.
    var connection = (SConnection)RuntimeHelpers.GetUninitializedObject(typeof(SConnection));
    connection.Connected = true;
    connection.SendList = new ConcurrentQueue<Packet>();
    connection.Observers = new List<SConnection>();
    return connection;
}

static Map LoadedMap(MapInfo info, params Point[] walkable)
{
    var map = new Map(info);
    var cells = new Cell[2, 2];
    foreach (Point point in walkable) cells[point.X, point.Y] = new Cell(point) { Map = map };
    map.OrderedObjects = [[], []];
    typeof(Map).GetProperty(nameof(Map.Cells)).SetValue(map, cells);
    typeof(Map).GetProperty(nameof(Map.Width)).SetValue(map, 2);
    typeof(Map).GetProperty(nameof(Map.Height)).SetValue(map, 2);
    return map;
}

static void Check(bool pass, string detail)
{
    if (!pass) throw new InvalidOperationException(detail);
}
