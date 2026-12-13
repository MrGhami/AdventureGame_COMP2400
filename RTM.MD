# GDD Requirement Traceability Matrix

- **GDD version:** 1.7.0 (Revision 2026.11.30.8)
- **Status key:** VERIFIED = implemented and covered by passing automated tests and a recorded demonstration run.
- **Demonstration runs:** files in [`docs/demo`](docs/demo) (see README §4). Run the automated checks with `dotnet test`.

| Requirement | Implementation / Artifact | Verification / Evidence | Status | Notes |
| --- | --- | --- | --- | --- |
| AGB-FR-001 | `Room`, `Room.Connect` (reciprocal links); 8 rooms built in `Program.Main` | `RoomTests`, `RoomConnectionTests`; demo runs A, C | VERIFIED | Entrance, Gallery, Archive, Chapel, Crypt, Storage, Workshop, Inner Hall. |
| AGB-FR-002 | `Program.ShowRoom(Player)` on entry and `LOOK` | `LampTests`, `DoorTests`, `LeverTests`; runs A, C | VERIFIED | Shows description, exits, items, doors, mechanisms, creatures, and chest. |
| AGB-FR-003 | `Player.TryMove` (neighbor, Door, and Goblin checks); `GoCommand` | `PlayerTests`, `DoorTests.TryMove_RejectsClosedDoorWithoutChangingReturnDirection`, `FinalDungeonTests.UnlockedClosedDoor_BlocksUntilOpenedWithoutAKey`; run A | VERIFIED | Closed doors block movement until opened. |
| AGB-FR-004 | `Player.TryMove` failure messages; `GoCommand` "You remain in …" | `PlayerTests.TryMove_MissingExitPreservesLocation`, `TryMove_UnsupportedDirectionPreservesLocation`; runs A, B | VERIFIED | Location and return direction stay unchanged on failure. |
| AGB-FR-005 | `Room.IsLit`, `Program.HasLight`, guarded `ShowRoom(Player)` | `DarknessStateTests`, `LampTests.ActiveLamp_IlluminatesArchiveAfterDropAndCanBeRecovered`, `FinalDungeonTests.ActiveLampInAnotherRoom_DoesNotIlluminateTheCrypt`; run C | VERIFIED | A switched-on Lamp lights only the room that contains it. |
| AGB-FR-006 | Central Grue check in `Program.Main` (syntax → hazard → execute); `Player.ReturnDirection`; safe Lamp reactivation | `GrueCommandTests`, `FinalDungeonTests.DarkCrypt_OtherAvailableExitIsFatalButEntryRouteIsSafe`, `DroppedSwitchedOffLampInDarkness_DoesNotProtectTakeOrUse`; runs C, D1–D5 | VERIFIED | Unknown/malformed commands and `QUIT` are safe; light loss is hazardous from the next command. |
| AGB-FR-007 | `Lamp : Item`, `Lamp.Toggle`, `Lamp.TryUse` | `LampTests`, `ItemUseTests.VirtualUse_SelectsLampOverrideAndOrdinaryItemFallback`; run C | VERIFIED | Must be carried to toggle; TAKE/DROP keep the switch state; USE does not auto-display the room. |
| AGB-FR-008 | `Room.Items`, `Room.PlaceItem` | `ItemTests.Room_StoresOriginalReferencesAndRejectsDuplicatePlacement`; run A | VERIFIED | |
| AGB-FR-009 | `Player.TryTake`, `TakeCommand` | `TakeTests`; run A | VERIFIED | |
| AGB-FR-010 | `Player.Inventory`, `Program.ShowInventory`, `InventoryCommand` | `TakeTests.TryTake_CarriesOriginalItemsFromDifferentRooms`; run A | VERIFIED | |
| AGB-FR-011 | `Player.TryDrop`, `DropCommand` | `TakeTests.TryDrop_PersistsThroughTravelAndCanBeRetaken`; run A | VERIFIED | |
| AGB-FR-012 | `UseCommand` (selects a carried item), virtual `Item.TryUse` | `ItemUseTests`, `LampTests.UseCommand_ImplementsTheInheritedInterface`; runs A, B | VERIFIED | `USE <object> [ON <target>]` grammar via `UseCommand.TryParseArguments`. |
| AGB-FR-013 | Overrides in `Lamp`, `Potion`, `Weapon`; `Player.TryRecoverWithPotion`; `Room.RemoveGoblin` | `ItemUseTests` (Potion healthy/wounded, Weapon named/unavailable target); run A | VERIFIED | Lamp and Potion reject a target; Weapon requires one. |
| AGB-FR-014 | `Door` (Iron Door locked, Wooden Door unlocked and closed), `TreasureChest` (locked) | `DoorTests`, `FinalDungeonTests.UnlockedClosedDoor_BlocksUntilOpenedWithoutAKey`, `TreasureChestTests`; run A | VERIFIED | |
| AGB-FR-015 | `Door.TryOpen`, `TreasureChest.TryOpen` (exact key reference, not consumed) | `DoorTests.TryOpen_RequiresExactCarriedKeyAndDoesNotConsumeIt`, `TreasureChestTests.Chest_BeginsLockedWithContainedTreasureAndRejectsLookalikeKey`; run A | VERIFIED | The Iron Key cannot open the chest. |
| AGB-FR-016 | `IOpenable`, `OpenCommand`, `Room.FindOpenable` | `DoorTests.UnlockedDoor_OpensWithoutAKey`, `TreasureChestTests.Chest_OpeningReleasesSameItemOnceAndTakeMovesItToPlayer`; runs A, B | VERIFIED | Repeated OPEN reports "already open" without a state change. |
| AGB-FR-017 | `Lever : IInteractable`, `Room.PlaceInteractable`, `InteractCommand` | `LeverTests`, `InteractableTests`; run A | VERIFIED | Repeated INTERACT reports the passage is already open. |
| AGB-FR-018 | `Room.Goblins`, `Room.PlaceGoblin` | `GoblinTests.Placement_*` | VERIFIED | |
| AGB-FR-019 | abstract `Creature`, `Goblin : Creature` (`GuardedDirection`, `TryBlockPassage`); Grue in `Program` | `GoblinTests`, `CreatureTests`; runs A, E | VERIFIED | The Goblin reacts only to its guarded exit; the Grue only to darkness. |
| AGB-FR-020 | `Goblin.TryBlockPassage`, `Player.ReceiveGoblinAttack`, `Weapon.TryUse` | `GoblinTests.GuardedMovement_WoundsThenDefeatsWithoutMoving`, `ItemUseTests.Weapon_DefeatsLocalGoblinAndUnblocksInheritedMovement`; runs A, E | VERIFIED | |
| AGB-FR-021 | `TreasureChest` holding the Treasure; `Room.PlaceChest` | `TreasureChestTests.Chest_BeginsLockedWithContainedTreasureAndRejectsLookalikeKey` | VERIFIED | |
| AGB-FR-022 | `TreasureChest.TryOpen` releases the Treasure into `Room.Items` once | `TreasureChestTests`, `GrueCommandTests.Treasure_LockedThenReleasedAndTakenEndsGameInVictory`; run A | VERIFIED | `TAKE TREASURE` fails before the chest is open. |
| AGB-FR-023 | `player.Carries(treasure)` check in `Program.Main` | `GrueCommandTests.Treasure_LockedThenReleasedAndTakenEndsGameInVictory`, `Treasure_OpeningWithoutTakeDoesNotWin`; run A | VERIFIED | Opening the chest alone does not win. |
| AGB-FR-024 | `PlayerHealth`, `Player.Defeat`, `Player.IsDefeated`, shared game-over check | `GoblinTests`, `GrueCommandTests`; runs D1–D5, E | VERIFIED | Grue and Goblin defeat share one termination path. |
| AGB-FR-025 | `QUIT` branch in `Program.Main`; EOF maps to `QUIT` | `InputTests.NormalizeInput_NullStillMapsToQuit`; runs B (lit), C (dark) | VERIFIED | |
| AGB-RULE-001 | Unique placement at world construction; transfers move the same reference | `ItemTests`, `TakeTests`, `TreasureChestTests` | VERIFIED | Designer-enforced invariant (no global registry), as the GDD allows. |
| AGB-RULE-002 | `Player.TryTake` / `TryDrop` use `Room.RemoveItem` / `PlaceItem` | `TakeTests` | VERIFIED | |
| AGB-RULE-003 | Persistent objects (rooms, doors, lever links, removed Goblin, items) | `TakeTests.TryDrop_PersistsThroughTravelAndCanBeRetaken`, `LeverTests`, `ItemUseTests`; run A (revisits) | VERIFIED | |
| AGB-RULE-004 | Commands reject inapplicable targets (`TAKE LEVER`, `INTERACT IRON DOOR`, `USE OLD COIN`) | `LeverTests.DisplayAndInventory_UseCorrectObjectCategories`, `ItemUseTests`; runs A, B | VERIFIED | The Grue still takes precedence in darkness. |
| AGB-RULE-005 | Polymorphism: `Item.TryUse` overrides; `IOpenable`; `IInteractable` | `ItemUseTests`, `TreasureChestTests.Room_FindOpenableRetainsIronDoorAndFindsTheChest`, `InteractableTests` | VERIFIED | |
| AGB-NFR-001 | Console text interface (`Program.Main`) | All console play-through tests; all demo runs | VERIFIED | |
| AGB-NFR-002 | Feedback messages for every command outcome | `GrueCommandTests`, `FinalDungeonTests`; run B | VERIFIED | |
| AGB-NFR-003 | `NormalizeInput`, per-command `HasValidArguments`, null-safe lookups | `InputTests`, `GrueCommandTests`; run B | VERIFIED | Invalid input never crashes the game. |
| AGB-NFR-004 | Repeatable demonstration scripts | `docs/demo/*.txt`; README §4 | VERIFIED | Runs A–E cover every GDD §9 checklist item. |
| AGB-NFR-005 | `AdventureGame.slnx`, game and test projects, README build instructions | `dotnet restore`, `dotnet build`, `dotnet test`, `dotnet run` | VERIFIED | |
| AGB-NFR-006 | `ICommand.DescribeInterruptedAttempt` in every command | `GrueCommandTests.InterruptedCommands_KeepTheirNarrationAndSkipNormalEffects`; runs D1–D5 | VERIFIED | Narration never reveals hidden contents or claims success. |

## Bonus

| Feature | Implementation | Evidence |
| --- | --- | --- |
| Dungeon map (`MAP`) | `MapCommand`, `Player.VisitedRooms`, `Player.HasVisited` | `MapCommandTests`; run A |
