using Library;
using Library.Network;
using Library.SystemModels;
using Server.DBModels;
using Server.Envir;
using Server.Models.Monsters;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using S = Library.Network.ServerPackets;

namespace Server.Models
{
    public sealed class Map
    {
        public MapInfo Info { get; }
        public InstanceInfo Instance { get; }
        public byte InstanceSequence { get; }
        public int RespawnIndex { get; }

        public int Width { get; private set; }
        public int Height { get; private set; }

        public bool HasSafeZone { get; set; }

        public Cell[,] Cells { get; private set; }
        public List<Cell> ValidCells { get; } = new List<Cell>();
        private DistributedRespawnMap _distributedRespawns;
        private readonly List<SpawnInfo> _distributedRules = new();

        internal void RegisterDistributedRule(SpawnInfo rule) => _distributedRules.Add(rule);
        private DistributedRespawnMap DistributedRespawns => _distributedRespawns ??= new DistributedRespawnMap(this);
        internal int DistributedTarget(SpawnInfo rule) => DistributedRespawns.GetTarget(rule, _distributedRules);
        internal bool TrySpawnDistributed(MonsterObject mob) => DistributedRespawns.TrySpawn(mob);

        public List<MapObject> Objects { get; } = new List<MapObject>();
        public List<PlayerObject> Players { get; } = new List<PlayerObject>();
        public List<MonsterObject> Bosses { get; } = new List<MonsterObject>();
        public List<CastleFlag> CastleFlags { get; } = new List<CastleFlag>();
        public List<CastleGate> CastleGates { get; } = new List<CastleGate>();
        public List<CastleGuard> CastleGuards { get; } = new List<CastleGuard>();
        public List<NPCObject> NPCs { get; } = new List<NPCObject>();
        public HashSet<MapObject>[] OrderedObjects;

        public DateTime LastProcess, LastPlayer;
        public DateTime InstanceExpiry;

        public DateTime HalloweenEventTime, ChristmasEventTime;

        public Map(MapInfo info, InstanceInfo instance = null, byte instanceSequence = 0, int respawnIndex = 0)
        {
            Info = info;
            RespawnIndex = respawnIndex;

            if (instance != null)
            {
                Instance = instance;
                InstanceSequence = instanceSequence;
                InstanceExpiry = instance.TimeLimitInMinutes > 0 ? SEnvir.Now.AddMinutes(instance.TimeLimitInMinutes) : DateTime.MinValue;
            }
        }

        public void Load()
        {
            // 2026-10-18：DB 里的地图文件名与磁盘文件大小写不一致有 10 例（如 MapInfo.FileName="d501"
            // 而磁盘是 "D501.map"；客户端 MapView.ResolveMapFile 早已有回退，服务端没有）——
            // Linux 文件系统区分大小写，直接用 DB 名字拼路径会 FileNotFound，整张图不可用。
            string path = Path.Combine(Config.MapPath, Info.FileName + ".map");

            if (!File.Exists(path) && Directory.Exists(Config.MapPath))
            {
                try
                {
                    foreach (var candidate in Directory.EnumerateFiles(Config.MapPath, "*.map"))
                    {
                        if (string.Equals(Path.GetFileNameWithoutExtension(candidate), Info.FileName,
                                StringComparison.OrdinalIgnoreCase))
                        {
                            SEnvir.Log($"Map {Info.FileName}: 文件名大小写回退到 {Path.GetFileName(candidate)}。");
                            path = candidate;
                            break;
                        }
                    }
                }
                catch (Exception ex)
                {
                    SEnvir.Log($"Map {Info.FileName}: 扫描地图目录失败 {Config.MapPath}: {ex.Message}");
                }
            }

            if (!File.Exists(path))
            {
                SEnvir.Log($"Map: {path} not found.");
                return;
            }

            byte[] fileBytes = File.ReadAllBytes(path);

            Width = fileBytes[23] << 8 | fileBytes[22];
            Height = fileBytes[25] << 8 | fileBytes[24];

            Cells = new Cell[Width, Height];

            int offSet = 28 + Width * Height / 4 * 3;

            // 2026-10-18：发行数据里存在 **13 字节/格** 的 .map（39 张：D601–D619、0_00xx、d60x–d61x 等；
            // 空间连通性检验 + 三副本 MD5 一致，证明是另一种格大小而非拷贝损坏）。
            // 这里原来硬编码 * 14，读这些图会越界（IndexOutOfRangeException），整张图不可用。
            // 按文件实际长度推算格大小；两种布局的 flag 都在 +0，所以只需换步长。
            int stride = 14;
            if (Width > 0 && Height > 0 && fileBytes.Length > offSet)
            {
                int perCell = (fileBytes.Length - offSet) / (Width * Height);
                if (perCell is 13 or 14) stride = perCell;
            }
            if (stride != 14)
                SEnvir.Log($"Map {Info.FileName}: 单元格 {stride} 字节/格（非默认 14），按该步长读取。");

            for (int x = 0; x < Width; x++)
                for (int y = 0; y < Height; y++)
                {
                    byte flag = fileBytes[offSet + (x * Height + y) * stride];

                    if ((flag & 0x02) != 2 || (flag & 0x01) != 1) continue;

                    ValidCells.Add(Cells[x, y] = new Cell(new Point(x, y)) { Map = this });
                }

            OrderedObjects = new HashSet<MapObject>[Width];
            for (int i = 0; i < OrderedObjects.Length; i++)
                OrderedObjects[i] = new HashSet<MapObject>();
        }
        public void Setup()
        {
            CreateGuards();

            CreateCastleFlags();
            CreateCastleGates();
            CreateCastleGuards();

            CreateCellRegions();

            LastPlayer = SEnvir.Now;
        }

        private void CreateGuards()
        {
            foreach (GuardInfo info in Info.Guards)
            {
                if (info.Monster == null)
                {
                    SEnvir.Log($"Failed to spawn Unset Guard Map:{Info.Description}, Location: {info.X}, {info.Y}");
                    continue;
                }

                MonsterObject mob = MonsterObject.GetMonster(info.Monster);
                mob.Direction = info.Direction;

                if (!mob.Spawn(this, new Point(info.X, info.Y)))
                {
                    SEnvir.Log($"Failed to spawn Guard Map:{Info.Description}, Location: {info.X}, {info.Y}");
                    continue;
                }
            }
        }

        private void CreateCastleFlags()
        {
            foreach (var castle in Info.Castles)
            {
                foreach (var info in castle.Flags)
                {
                    CastleFlag mob = MonsterObject.GetMonster(info.Monster) as CastleFlag;

                    mob.Castle = castle;

                    if (!mob.Spawn(castle, info))
                    {
                        SEnvir.Log($"Failed to spawn Flag Map:{Info.Description}, Location: {info.X}, {info.Y}");
                        continue;
                    }
                }
            }
        }
        private void CreateCastleGates()
        {
            foreach (var castle in Info.Castles)
            {
                foreach (var gate in castle.Gates)
                {
                    var mob = CastleGates.FirstOrDefault(x => x.GateInfo == gate);

                    if (mob == null)
                    {
                        mob = MonsterObject.GetMonster(gate.Monster) as CastleGate;

                        mob.Spawn(castle, gate);
                    }
                    else
                    {
                        mob.RepairGate();
                    }
                }
            }
        }
        private void CreateCastleGuards()
        {
            foreach (var castle in Info.Castles)
            {
                foreach (var guard in castle.Guards)
                {
                    var mob = CastleGuards.FirstOrDefault(x => x.GuardInfo == guard);

                    if (mob == null)
                    {
                        mob = MonsterObject.GetMonster(guard.Monster) as CastleGuard;

                        mob.Spawn(castle, guard);
                    }
                    else
                    {
                        mob.RepairGuard();
                    }
                }
            }
        }

        public void CreateCellRegions()
        {
            foreach (MapRegion region in Info.Regions)
            {
                if (region.RegionType != RegionType.Area) continue;

                IEnumerable<Point> points = region.PointList ?? (IEnumerable<Point>)region.GetPoints(Width);

                foreach (Point sPoint in points)
                {
                    Cell source = GetCell(sPoint);

                    if (source == null)
                    {
                        SEnvir.Log($"[Cell] Bad Point, Source: {Info.FileName} {region.Description}, X:{sPoint.X}, Y:{sPoint.Y}");
                        continue;
                    }

                    source.AddRegion(region);
                }
            }
        }

        public void RefreshFlags()
        {
            foreach (var ob in CastleFlags)
            {
                ob.Refresh();
            }
        }

        public void Process()
        {
            if (LastPlayer.AddMinutes(1) < SEnvir.Now && Players.Any())
            {
                LastPlayer = SEnvir.Now;
            }
        }

        public void AddObject(MapObject ob)
        {
            Objects.Add(ob);

            switch (ob.Race)
            {
                case ObjectType.Player:
                    Players.Add((PlayerObject)ob);
                    break;
                case ObjectType.Item:
                    break;
                case ObjectType.NPC:
                    NPCs.Add((NPCObject)ob);
                    break;
                case ObjectType.Spell:
                    break;
                case ObjectType.Monster:
                    MonsterObject mob = (MonsterObject)ob;
                    if (mob.MonsterInfo.IsBoss)
                        Bosses.Add(mob);
                    break;
            }
        }
        public void RemoveObject(MapObject ob)
        {
            Objects.Remove(ob);

            switch (ob.Race)
            {
                case ObjectType.Player:
                    Players.Remove((PlayerObject)ob);
                    break;
                case ObjectType.Item:
                    break;
                case ObjectType.NPC:
                    NPCs.Remove((NPCObject)ob);
                    break;
                case ObjectType.Spell:
                    break;
                case ObjectType.Monster:
                    MonsterObject mob = (MonsterObject)ob;
                    if (mob.MonsterInfo.IsBoss)
                        Bosses.Remove(mob);
                    break;
            }
        }

        public Cell GetCell(int x, int y)
        {
            if (x < 0 || x >= Width || y < 0 || y >= Height) return null;

            return Cells[x, y];
        }
        public Cell GetCell(Point location)
        {
            return GetCell(location.X, location.Y);
        }

        public List<Cell> GetCells(Point location, int minRadius, int maxRadius, bool randomOrder = false, bool circle = false)
        {
            List<Cell> cells = new List<Cell>();

            // Iterate over a square bounding box that covers the circle
            for (int y = location.Y - maxRadius; y <= location.Y + maxRadius; y++)
            {
                if (y < 0 || y >= Height) continue;

                for (int x = location.X - maxRadius; x <= location.X + maxRadius; x++)
                {
                    if (x < 0 || x >= Width) continue;

                    // Compute Manhattan/Euclidean distance depending on circle flag
                    int dx = x - location.X;
                    int dy = y - location.Y;

                    double distance = circle
                        ? Math.Sqrt(dx * dx + dy * dy)   // Euclidean distance for circle
                        : Math.Max(Math.Abs(dx), Math.Abs(dy)); // Chebyshev distance for square/diamond

                    // Only keep cells inside the desired radius range
                    if (distance < minRadius || distance > maxRadius)
                        continue;

                    Cell cell = Cells[x, y];
                    if (cell == null) continue;

                    cells.Add(cell);
                }
            }

            if (randomOrder)
            {
                return cells.OrderBy(item => SEnvir.Random.Next()).ToList();
            }

            return cells;
        }

        public Point GetRandomLocation()
        {
            return ValidCells.Count > 0 ? ValidCells[SEnvir.Random.Next(ValidCells.Count)].Location : Point.Empty;
        }

        public Point GetRandomLocation(Point location, int range, int attempts = 25)
        {
            int minX = Math.Max(0, location.X - range);
            int maxX = Math.Min(Width, location.X + range);
            int minY = Math.Max(0, location.Y - range);
            int maxY = Math.Min(Height, location.Y + range);

            for (int i = 0; i < attempts; i++)
            {
                Point test = new Point(SEnvir.Random.Next(minX, maxX), SEnvir.Random.Next(minY, maxY));

                if (GetCell(test) != null)
                    return test;
            }

            return Point.Empty;
        }

        public Point GetRandomLocation(int minX, int maxX, int minY, int maxY, int attempts = 25)
        {
            for (int i = 0; i < attempts; i++)
            {
                Point test = new Point(SEnvir.Random.Next(minX, maxX), SEnvir.Random.Next(minY, maxY));

                if (GetCell(test) != null)
                    return test;
            }

            return Point.Empty;
        }

        public void Broadcast(Point location, Packet p)
        {
            foreach (PlayerObject player in Players)
            {
                if (!Functions.InRange(location, player.CurrentLocation, Config.MaxViewRange)) continue;
                player.Enqueue(p);
            }
        }
        public void Broadcast(Packet p)
        {
            foreach (PlayerObject player in Players)
                player.Enqueue(p);
        }
    }

    public class SpawnInfo
    {
        public RespawnInfo Info;
        public Map CurrentMap;

        public DateTime NextSpawn;
        public int AliveCount;

        public DateTime LastCheck;
        internal bool UsesDistributedPlacement { get; }

        public SpawnInfo(RespawnInfo info, InstanceInfo instance, byte index)
        {
            Info = info;
            CurrentMap = SEnvir.GetMap(info.Region.Map, instance, index);
            LastCheck = SEnvir.Now;
            UsesDistributedPlacement = Config.DistributeOrdinaryRespawns && instance == null && info.RespawnIndex == 0 && !info.EventSpawn &&
                !info.Announce && info.Delay < 1000000 && info.Monster is { IsBoss: false, AI: >= 0 and not (30 or 69) } monster &&
                monster.Flag is not (MonsterFlag.CastleDefense or MonsterFlag.CastleObjective or MonsterFlag.Blocker) &&
                (info.Region.QuestTasks?.Count ?? 0) == 0 &&
                SEnvir.MovementInfoList?.Binding.Any(move => move.NeedSpawn == info) != true;
            if (UsesDistributedPlacement) CurrentMap?.RegisterDistributedRule(this);
        }

        internal int ConfiguredTarget => Info.Monster.IsBoss || CurrentMap.Info.Dungeon == null
            ? Math.Max(0, Info.Count)
            : (int)Math.Ceiling(Math.Clamp(Info.Count * CurrentMap.Info.Dungeon.SpawnMultiplier, 0M, int.MaxValue));

        public void DoSpawn(bool eventSpawn)
        {
            if (CurrentMap == null || CurrentMap.RespawnIndex != Info.RespawnIndex) return;

            if (!eventSpawn)
            {
                if (Info.EventSpawn || SEnvir.Now < NextSpawn) return;

                if (Info.Delay >= 1000000)
                {
                    TimeSpan timeofDay = TimeSpan.FromMinutes(Info.Delay - 1000000);

                    if (LastCheck.TimeOfDay >= timeofDay || SEnvir.Now.TimeOfDay < timeofDay)
                    {
                        LastCheck = SEnvir.Now;
                        return;
                    }

                    LastCheck = SEnvir.Now;
                }
                else
                {
                    if (Info.Announce)
                        NextSpawn = SEnvir.Now.AddSeconds(Info.Delay * 60);
                    else
                        NextSpawn = SEnvir.Now.AddSeconds(SEnvir.Random.Next(Info.Delay * 60) + Info.Delay * 30);

                }
            }

            bool distribute = UsesDistributedPlacement && !eventSpawn;
            int spawnCount = distribute ? CurrentMap.DistributedTarget(this) : ConfiguredTarget;
            if (AliveCount >= spawnCount) return;
            for (int i = AliveCount; i < spawnCount; i++)
            {
                MonsterObject mob = MonsterObject.GetMonster(Info.Monster);

                if (!Info.Monster.IsBoss)
                {
                    if (SEnvir.Now > CurrentMap.HalloweenEventTime && SEnvir.Now <= Config.HalloweenEventEnd)
                    {
                        mob = new HalloweenMonster { MonsterInfo = Info.Monster, HalloweenEventMob = true };
                        CurrentMap.HalloweenEventTime = SEnvir.Now.AddHours(1);
                    }
                    else if (SEnvir.Now > CurrentMap.ChristmasEventTime && SEnvir.Now <= Config.ChristmasEventEnd)
                    {
                        mob = new ChristmasMonster { MonsterInfo = Info.Monster, ChristmasEventMob = true };
                        CurrentMap.ChristmasEventTime = SEnvir.Now.AddMinutes(20);
                    }
                }

                mob.SpawnInfo = this;

                bool placed = distribute ? CurrentMap.TrySpawnDistributed(mob)
                    : mob.Spawn(Info.Region, CurrentMap.Instance, CurrentMap.InstanceSequence);
                if (!placed)
                {
                    mob.SpawnInfo = null;
                    if (distribute) break; // This map has no free eligible cells in this pass.
                    continue;
                }

                if (Info.Announce)
                {
                    if (Info.Delay >= 1000000)
                    {
                        foreach (SConnection con in SEnvir.Connections)
                            con.ReceiveChat($"{mob.MonsterInfo.MonsterName} has appeared.", MessageType.System);
                    }
                    else
                    {
                        foreach (SConnection con in SEnvir.Connections)
                            con.ReceiveChat(string.Format(con.Language.BossSpawn, CurrentMap.Info.Description), MessageType.System);
                    }
                }

                mob.DropSet = Info.DropSet;
                AliveCount++;
            }
        }
    }

    public class Cell
    {
        private static readonly List<MapRegion> EmptyRegions = new List<MapRegion>(0);

        public Point Location;

        public Map Map;

        public List<MapObject> Objects;
        public SafeZoneInfo SafeZone;

        public List<MovementInfo> Movements;

        public List<MapRegion> Regions = EmptyRegions;

        public List<QuestTask> QuestTasks;

        public Cell(Point location)
        {
            Location = location;
        }

        public void AddRegion(MapRegion region)
        {
            if (ReferenceEquals(Regions, EmptyRegions))
                Regions = new List<MapRegion>();

            Regions.Add(region);
        }


        public void AddObject(MapObject ob)
        {
            if (Objects == null)
                Objects = new List<MapObject>();

            Objects.Add(ob);

            ob.CurrentMap = Map;
            ob.CurrentLocation = Location;

            Map.OrderedObjects[Location.X].Add(ob);
        }
        public void RemoveObject(MapObject ob)
        {
            Objects.Remove(ob);

            if (Objects.Count == 0)
                Objects = null;

            Map.OrderedObjects[Location.X].Remove(ob);
        }
        public bool IsBlocking(MapObject checker, bool cellTime)
        {
            if (Objects == null) return false;

            foreach (MapObject ob in Objects)
            {
                if (!ob.Blocking) continue;
                if (cellTime && SEnvir.Now < ob.CellTime) continue;

                if (ob.Stats == null) return true;

                if (ob.Buffs.Any(x => x.Type == BuffType.Cloak || x.Type == BuffType.Transparency) && ob.Level > checker.Level && !ob.InGroup(checker)) continue;


                return true;
            }

            return false;
        }

        public Cell GetMovement(MapObject ob) => GetMovement(ob, out _);

        internal Cell GetMovement(MapObject ob, out MovementInfo crossed)
        {
            crossed = null;
            //TODO - This is probably not efficient for large regions. Find a better way to check when object has joined or left a region
            if (QuestTasks != null && QuestTasks.Count > 0)
            {
                if (ob.Race == ObjectType.Player)
                {
                    PlayerObject player = (PlayerObject)ob;

                    foreach (var task in QuestTasks)
                    {
                        var userQuest = player.Quests.FirstOrDefault(x => x.QuestInfo == task.Quest && !x.Completed);

                        if (userQuest == null) continue;

                        UserQuestTask userTask = userQuest.Tasks.FirstOrDefault(x => x.Task == task);

                        if (userTask?.Completed == true) continue;

                        if (userTask == null)
                        {
                            userTask = SEnvir.UserQuestTaskList.CreateNewObject();
                            userTask.Task = task;
                            userTask.Quest = userQuest;
                        }

                        userTask.Amount = 1;

                        player.Enqueue(new S.QuestChanged { Quest = userQuest.ToClientInfo() });
                    }
                }
            }

            if (ob.Race == ObjectType.Player)
            {
                PlayerObject player = (PlayerObject)ob;

                foreach (var region in Regions.Except(player.CurrentCell.Regions))
                {
                    if (region.RegionType != RegionType.None && region.RegionType != RegionType.Area) continue;

                    player.LogMilestone(MilestoneType.Region, 1, region: region);
                }
            }

            if (Movements == null || Movements.Count == 0)
                return this;

            for (int i = 0; i < 5; i++) //20 Attempts to get movement;
            {
                MovementInfo movement = Movements[SEnvir.Random.Next(Movements.Count)];

                Map map = SEnvir.GetMap(movement.DestinationRegion.Map, Map.Instance, Map.InstanceSequence);

                if (movement.NeedInstance != null)
                {
                    if (ob.Race != ObjectType.Player) break;

                    if (Map.Instance != null) //Moving from instance
                    {
                        map = SEnvir.GetMap(movement.DestinationRegion.Map, null, 0);
                    }
                    else //Moving to instance
                    {
                        var (index, result) = ((PlayerObject)ob).GetInstance(movement.NeedInstance, walkOn: true);

                        if (result != InstanceResult.Success)
                        {
                            ((PlayerObject)ob).SendInstanceMessage(movement.NeedInstance, result);
                            break;
                        }

                        map = SEnvir.GetMap(movement.DestinationRegion.Map, movement.NeedInstance, index.Value);
                    }
                }

                if (map == null) break;

                Point destination = movement.DestinationRegion.PointList[SEnvir.Random.Next(movement.DestinationRegion.PointList.Count)];

                Cell cell = map.GetCell(destination);

                if (cell == null) continue;

                if (ob.Race == ObjectType.Player)
                {
                    bool allowed = true;
                    PlayerObject player = (PlayerObject)ob;

                    if (movement.DestinationRegion.Map.MinimumLevel > ob.Level && !player.Character.Account.TempAdmin)
                    {
                        player.Connection.ReceiveChatWithObservers(con => string.Format(con.Language.NeedLevel, movement.DestinationRegion.Map.MinimumLevel), MessageType.System);
                        break;
                    }
                    if (movement.DestinationRegion.Map.MaximumLevel > 0 && movement.DestinationRegion.Map.MaximumLevel < ob.Level && !player.Character.Account.TempAdmin)
                    {
                        player.Connection.ReceiveChatWithObservers(con => string.Format(con.Language.NeedMaxLevel, movement.DestinationRegion.Map.MaximumLevel), MessageType.System);
                        break;
                    }

                    if (movement.DestinationRegion.Map.RequiredClass != RequiredClass.None && movement.DestinationRegion.Map.RequiredClass != RequiredClass.All)
                    {
                        switch (player.Class)
                        {
                            case MirClass.Warrior:
                                if ((movement.DestinationRegion.Map.RequiredClass & RequiredClass.Warrior) != RequiredClass.Warrior)
                                    allowed = false;
                                break;
                            case MirClass.Wizard:
                                if ((movement.DestinationRegion.Map.RequiredClass & RequiredClass.Wizard) != RequiredClass.Wizard)
                                    allowed = false;
                                break;
                            case MirClass.Taoist:
                                if ((movement.DestinationRegion.Map.RequiredClass & RequiredClass.Taoist) != RequiredClass.Taoist)
                                    allowed = false;
                                break;
                            case MirClass.Assassin:
                                if ((movement.DestinationRegion.Map.RequiredClass & RequiredClass.Assassin) != RequiredClass.Assassin)
                                    allowed = false;
                                break;
                        }

                        if (!allowed)
                        {
                            player.Connection.ReceiveChatWithObservers(con => string.Format(con.Language.NeedClass, movement.DestinationRegion.Map.RequiredClass.ToString()), MessageType.System);

                            break;
                        }
                    }

                    if (movement.NeedSpawn != null)
                    {
                        SpawnInfo spawn = SEnvir.Spawns.FirstOrDefault(x => x.Info == movement.NeedSpawn);

                        if (spawn == null)
                            break;

                        if (spawn.AliveCount == 0)
                        {
                            player.Connection.ReceiveChatWithObservers(con => con.Language.NeedMonster, MessageType.System);
                            break;
                        }
                    }

                    if (movement.NeedHole)
                    {
                        var holes = Objects?.OfType<SpellObject>().Any(m => m.Effect == SpellEffect.ZombieHole && m.CurrentLocation == Location) ?? false;

                        if (!holes)
                            break;
                    }

                    if (movement.NeedItem != null)
                    {
                        if (player.GetItemCount(movement.NeedItem) == 0)
                        {
                            player.Connection.ReceiveChatWithObservers(con => string.Format(con.Language.NeedItem, movement.NeedItem.ItemName), MessageType.System);
                            break;
                        }

                        player.TakeItem(movement.NeedItem, 1);
                    }

                    switch (movement.Effect)
                    {
                        case MovementEffect.SpecialRepair:
                            player.SpecialRepair(EquipmentSlot.Weapon);
                            player.SpecialRepair(EquipmentSlot.Shield);
                            player.SpecialRepair(EquipmentSlot.Helmet);
                            player.SpecialRepair(EquipmentSlot.Armour);
                            player.SpecialRepair(EquipmentSlot.Necklace);
                            player.SpecialRepair(EquipmentSlot.BraceletL);
                            player.SpecialRepair(EquipmentSlot.BraceletR);
                            player.SpecialRepair(EquipmentSlot.RingL);
                            player.SpecialRepair(EquipmentSlot.RingR);
                            player.SpecialRepair(EquipmentSlot.Shoes);

                            player.RefreshStats();
                            break;
                    }
                }

                // Preserve the first accepted edge, even if its landing resolves another portal.
                crossed = movement;
                return cell.GetMovement(ob);
            }

            return this;
        }

        // Called only by the client Move path after it has committed the resolved landing.
        internal void NotifyGmInspectPortalCrossed(PlayerObject player, MovementInfo movement, Cell landing)
        {
            if (movement == null || landing == this || player.CurrentCell != landing ||
                player.Connection?.CanNotifyGmInspectPortalCrossed(player) != true) return;

            player.Connection.Enqueue(new S.GmInspectPortalCrossed
            {
                MovementIndex = movement.Index,
                SourceMapIndex = Map.Info.Index,
                SourceInstanceIndex = Map.Instance?.Index ?? -1,
                SourceLocation = Location,
                DestinationMapIndex = landing.Map.Info.Index,
                DestinationInstanceIndex = landing.Map.Instance?.Index ?? -1,
                DestinationLocation = landing.Location,
            });
        }
    }
}
