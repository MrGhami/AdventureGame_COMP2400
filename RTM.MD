# GDD Requirement Traceability Matrix

GDD version: 1.7.0 (Revision 2026.11.30.8)

| Requirement | Implementation / Artifact | Verification / Evidence | Status | Notes |
| --- | --- | --- | --- | --- |
| AGB-FR-001 | Workshop, validated reciprocal `Room.Connect`, inherited `TryMove` | Initial-null, reciprocal-identity, before/after GO, and post-interaction Door travel checks | IMPLEMENTED—UNVERIFIED | Connection creation is delegated to Room; existing movement and Door checks remain. |
| AGB-FR-002 | Workshop, validated reciprocal `Room.Connect`, inherited `TryMove` | Initial-null, reciprocal-identity, before/after GO, and post-interaction Door travel checks | IMPLEMENTED—UNVERIFIED | Connection creation is delegated to Room; existing movement and Door checks remain. |
| AGB-FR-003 | Door-aware, Goblin-aware `Player.TryMove` | Blocked location and direction; post-retreat NORTH assertions | IMPLEMENTED—UNVERIFIED | Current lesson's movement slice only. |
| AGB-FR-004 | Door-aware, Goblin-aware `Player.TryMove` | Blocked location and direction; post-retreat NORTH assertions | IMPLEMENTED—UNVERIFIED | Current lesson's movement slice only. |
| AGB-FR-005 | Existing Grue check and guarded `ShowRoom(Player)` | Dark OPEN, malformed OPEN, hidden-Chest tests | IMPLEMENTED—UNVERIFIED | Inherited behavior receives targeted regression checks. |
| AGB-FR-006 | Existing Grue check and guarded `ShowRoom(Player)` | Dark OPEN, malformed OPEN, hidden-Chest tests | IMPLEMENTED—UNVERIFIED | Inherited behavior receives targeted regression checks. |
| AGB-FR-007 | Existing Grue check, Lamp exception, Lamp override | Dark unsafe USE and Lamp toggle regressions | IMPLEMENTED—UNVERIFIED | Grue evaluation remains before normal use. |
| AGB-FR-008 | Inherited transfer methods and one *Lamp* instance | Reference-identity tests and TAKE/DROP scenarios | IMPLEMENTED—UNVERIFIED | Transfers preserve *Lamp* identity and switch state. |
| AGB-FR-009 | `Room.Items`, `Player.TryTake`, `Player.Inventory` | Treasure transfer and noncollectible Chest cases | IMPLEMENTED—UNVERIFIED | Uses inherited Item-transfer operations. |
| AGB-FR-010 | `Room.Items`, `Player.TryTake`, `Player.Inventory` | Treasure transfer and noncollectible Chest cases | IMPLEMENTED—UNVERIFIED | Uses inherited Item-transfer operations. |
| AGB-FR-011 | `Room.Items`, `Player.TryTake`, `Player.Inventory` | Treasure transfer and noncollectible Chest cases | IMPLEMENTED—UNVERIFIED | Uses inherited Item-transfer operations. |
| AGB-FR-012 | `Item.TryUse`, `UseCommand.Execute`, Player inventory selection | Virtual-use and command scenarios | IMPLEMENTED—UNVERIFIED | A well-formed USE delegates to the selected carried Item. |
| AGB-FR-013 | Lamp, Potion, and Weapon overrides; Player recovery | Lamp, healthy/wounded Potion, and Weapon tests | IMPLEMENTED—UNVERIFIED | Healing consumes Potion only on success. |
| AGB-FR-014 | `IOpenable`, Door, TreasureChest, OpenCommand | Missing/wrong Key, repeat OPEN, Door regression | IMPLEMENTED—UNVERIFIED | Door behavior is preserved; Chest Key is not consumed. |
| AGB-FR-015 | `IOpenable`, Door, TreasureChest, OpenCommand | Missing/wrong Key, repeat OPEN, Door regression | IMPLEMENTED—UNVERIFIED | Door behavior is preserved; Chest Key is not consumed. |
| AGB-FR-016 | `IOpenable`, Door, TreasureChest, OpenCommand | Missing/wrong Key, repeat OPEN, Door regression | IMPLEMENTED—UNVERIFIED | Door behavior is preserved; Chest Key is not consumed. |
| AGB-FR-017 | Lever, `Room.PlaceLever`, `InteractCommand` | Direct state tests and console activation/repetition scenarios | IMPLEMENTED—UNVERIFIED | The Lever slice enables a previously unavailable passage. |
| AGB-FR-018 | `Room.Goblins`, `PlaceGoblin`, Workshop Goblin | Placement, unplaced direct-call, and visibility tests | PARTIAL | Current slice stores Goblins; broader creature variety remains. |
| AGB-FR-019 | `Goblin.GuardedDirection`, `FindGuard` | Registered, unplaced, remote, and unguarded cases | PARTIAL | Grue remains distinct; Goblin removal follows with Weapon. |
| AGB-FR-020 | Inherited Goblin and Program defeat path | Weapon traversal and fatal-Goblin paths | IMPLEMENTED—UNVERIFIED | No new movement or Goblin code required. |
| AGB-FR-021 | `TreasureChest`, `Room.PlaceChest`, Inner Hall setup | Initial containment and locked-state tests | IMPLEMENTED—UNVERIFIED | Chest contains Treasure before release. |
| AGB-FR-022 | `TreasureChest.TryOpen`, `Room.PlaceItem`, inherited TAKE | Pre-opening rejection, single release, transfer tests | IMPLEMENTED—UNVERIFIED | Treasure is inaccessible to TAKE until release. |
| AGB-FR-023 | `Player.Carries(treasure)` in `Program.Main` | Winning console path and no-premature-win test | IMPLEMENTED—UNVERIFIED | Victory uses designated object identity. |
| AGB-FR-024 | Inherited Goblin and Program defeat path | Weapon traversal and fatal-Goblin paths | IMPLEMENTED—UNVERIFIED | No new movement or Goblin code required. |
| AGB-FR-025 | Existing QUIT branch | Separate quit scenario and post-Victory QUIT suppression | IMPLEMENTED—UNVERIFIED | QUIT remains normal game control. |
| AGB-RULE-001 | Contained reference, Room collection, Player inventory | Identity/location assertions and repeated OPEN | IMPLEMENTED—UNVERIFIED | Same Treasure instance persists across locations. |
| AGB-RULE-002 | Contained reference, Room collection, Player inventory | Identity/location assertions and repeated OPEN | IMPLEMENTED—UNVERIFIED | Same Treasure instance persists across locations. |
| AGB-RULE-003 | Contained reference, Room collection, Player inventory | Identity/location assertions and repeated OPEN | IMPLEMENTED—UNVERIFIED | Same Treasure instance persists across locations. |
| AGB-RULE-004 | `IOpenable` shared capability with distinct implementations | Interface lookup and unsupported TAKE/OPEN cases | IMPLEMENTED—UNVERIFIED | Objects differ in applicable actions and effects. |
| AGB-RULE-005 | `IOpenable` shared capability with distinct implementations | Interface lookup and unsupported TAKE/OPEN cases | IMPLEMENTED—UNVERIFIED | Objects differ in applicable actions and effects. |
| AGB-NFR-001 | Console command loop | Manual command scenarios | IMPLEMENTED—UNVERIFIED | Text interface. |
| AGB-NFR-002 | OPEN error and success feedback | Console and domain rejection cases | IMPLEMENTED—UNVERIFIED | Recognized but unavailable targets do not cause ordinary crashes. |
| AGB-NFR-003 | OPEN error and success feedback | Console and domain rejection cases | IMPLEMENTED—UNVERIFIED | Recognized but unavailable targets do not cause ordinary crashes. |
| AGB-NFR-004 | Full winning route and separate Grue/Goblin/QUIT paths | Repeatable manual scenarios provided, not yet executed | PARTIAL | Demonstration paths must be run and recorded. |
| AGB-NFR-005 | Existing solution plus build/run commands | `dotnet build`, `dotnet test`, `dotnet run` specified | PARTIAL | Final repository submission and build verification remain required. |
| AGB-NFR-006 | Guarded room display; existing command-start Grue logic | Player-based dark-room display and Grue regression tests | IMPLEMENTED—UNVERIFIED | Creature details remain concealed without illumination. |
