# GM inspection protocol checks

Run from the worktree root:

```sh
dotnet run --project Tests/GmInspectChecks --artifacts-path .artifacts/gm-check
```

Optionally pass the path of a pre-inspection or V1-only `LibraryCore.dll` after `--` to compare packet IDs and verify the capability handshake. The checks exercise production handlers, positioning, movement and wire serialization using an in-memory fixture, not a live server, save or client.

## Client contract

- After successful `StartGame`, send the legacy `C.SelectLanguage` with `Language = GmInspectProtocol.Probe` (`ZIRCON_GM_INSPECT_V1`). No response means unsupported; leave the feature unavailable. Do not send the new query until the capability response (`MapIndex = -1`) has `Allowed = true`. Reset this client-side state on logout/reconnect and probe again for each new game session.
- Send `C.GmInspectRequest { MapIndex = mapInfo.Index }` (database ID, not list position). Match `S.GmInspectResult.MapIndex` to the selected map. `Allowed` means permission, not query success; `Reason` is empty on success, otherwise `NotInGame`, `TestServerRequired`, `AdminRequired`, or `MapNotFound` (still authorized). Probe and query have separate per-connection 500 ms intervals; excess requests are silently dropped.
- See `LibraryCore/Network/GmInspectPackets.cs` for reflected payload fields. Ports are outgoing configured movements and include destination-map gates, not a player-specific evaluation. Destination point reasons: empty means walkable loaded base-map terrain, `BlockedTerrain`, `OutOfBounds`, or `TerrainUnknown`. Port summaries may additionally report `InvalidSourceTerrain`, `MissingDestinationMap`, `NoPoints`, or `CoordinatesUnavailable`. This does not predict actual traversal, occupancy, or instance availability.
- NPC positions are live on the loaded base map when `IsSpawned`, otherwise the first available configured region point when `HasLocation`. Service tags are static evidence from configured page dialog types and storage/teleport actions, not proof of access or service success. Empty tags mean no service was evidenced.
- Missing reference indices are `-1`; missing text (including unavailable `SystemDatabaseVersion`) is empty. Labels are capped at 256 characters. `Truncated` marks omitted rows/points or bounded NPC page traversal: up to 256 rows per list, 64 points per endpoint, and 128 NPC graph visits/entries per NPC.

### Travel and crossing evidence

- After `StartGame`, separately send `C.SelectLanguage { Language = GmInspectProtocol.TravelProbe }` (`ZIRCON_GM_INSPECT_TRAVEL_V1`). Enable the travel extension only on `S.GmInspectResult` with `MapIndex = GmInspectProtocol.TravelProbeMapIndex` (`-2`) and `Allowed = true`. A V1-only server ignores this probe; a V1-only client never receives travel packets. Reset both capabilities on logout/reconnect. The travel probe and travel requests have independent 500 ms intervals.
- `PortalEntrance` (`0`) takes the source `MapIndex` and exact `MovementIndex`; `NpcNearby` (`1`) takes the NPC map `MapIndex` and exact `NpcIndex` of a spawned NPC. Both position the active character one tile away. `Destination` (`2`) takes the destination `MapIndex` and exact `MovementIndex`. It prefers a safe configured landing; if that landing is a trigger, it can stage one tile away (`Success = true`, `Reason = "DestinationStagedAdjacent"`). `Location` in the request is ignored. Staging is base-world only; direct staging does not test traversal gates.
- `S.GmInspectTravelResult.Success` means positioning, never a successful conversation or portal crossing. Only on success does `Location` report the committed position. Treat other nonempty reasons as diagnostics and keep the two actions labeled separately.
- Private `S.GmInspectPortalCrossed` is emitted only after a successful client `C.Move` commits a portal landing. `MovementIndex`, `SourceMapIndex`, `SourceInstanceIndex`, and `SourceLocation` identify the first edge and its trigger; `DestinationMapIndex`, `DestinationInstanceIndex`, and `DestinationLocation` identify the final landing. Instance IDs of `-1` denote the base world. Match the edge and endpoints to the pending check. Missing or mismatched evidence is not confirmation; teleports and server-driven movement never produce this packet.
