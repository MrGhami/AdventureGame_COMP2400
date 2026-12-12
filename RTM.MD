# GDD Requirement Traceability Matrix

GDD version: 1.7.0 (Revision 2026.11.30.8)

| Requirement / Reference | Implementation / Artifact | Verification / Evidence | Status | Notes |
| --- | --- | --- | --- | --- |
| AGB-FR-001 | Inherited Room/Player operations; GO and LOOK command classes | Movement and console regression scenarios | PARTIAL | Blocked doors are later requirements. |
| AGB-FR-002 | Lit-room `ShowRoom`, guarded dark displays | Enter dark Archive; LOOK in Gallery | PARTIAL | Full visibility will include active light sources. |
| AGB-FR-003 | Existing `Player.TryMove` with return tracking | Movement test; lit-room failure and retreat scenarios | PARTIAL | Doors and blocked passages are later requirements. |
| AGB-FR-004 | Existing `Player.TryMove` with return tracking | Movement test; lit-room failure and retreat scenarios | PARTIAL | Doors and blocked passages are later requirements. |
| AGB-FR-005 | Inherited lighting; centralized Grue branch in `Program` | Existing Grue tests; fatal/retreat manual scenarios | PARTIAL | Lamp illumination deferred. |
| AGB-FR-006 | `Player.ReturnDirection`; centralized Grue branch before `ICommand.Execute` | `GrueCommandTests`, `CommandDispatchTests` | PARTIAL | Lamp exceptions and light-loss cases remain. |
| AGB-FR-008 | `Room.Items`, `PlaceItem`, `ShowRoom` | Room-collection test; Gallery LOOK | IMPLEMENTED—UNVERIFIED | Several collectible items in one room. |
| AGB-FR-009 | `Player.TryTake` delegated by `TakeCommand` | `CommandDispatchTests`, `TakeTests` | IMPLEMENTED—UNVERIFIED | No new transfer rule. |
| AGB-FR-010 | `Player.Inventory`, `ShowInventory` | Multi-item test; empty and populated INVENTORY | IMPLEMENTED—UNVERIFIED | Multi-item possession and display. |
| AGB-FR-011 | `Player.TryDrop` delegated by `DropCommand` | `TakeTests`; manual route | IMPLEMENTED—UNVERIFIED | Transfer to the current room. |
| AGB-FR-024 | Grue defeat exits the command loop | `GrueCommandTests` fatal movement and TAKE paths | PARTIAL | Other causes of defeat not yet introduced. |
| AGB-FR-025 | `QUIT` retained in `Program.Main` | Quit and EOF scenarios | IMPLEMENTED—UNVERIFIED | Same voluntary end-of-session behavior. |
| AGB-RULE-001 | Initial placement and transfer operations | Source/destination membership checks | PARTIAL | Cross-room setup duplicates are not prevented. |
| AGB-RULE-002 | `TryTake`, `TryDrop` | Transfer and rejection tests | IMPLEMENTED—UNVERIFIED | Successful operations move the original reference. |
| AGB-RULE-003 | Persistent room and player collections | Travel/drop/retake tests; manual route | PARTIAL | Item changes persist. |
| AGB-NFR-001 | Console command loop | Manual command scenarios | IMPLEMENTED—UNVERIFIED | Text interface. |
| AGB-NFR-002 | `TryTake`, `TryDrop`, console messages | Success and rejection scenarios | PARTIAL | Explanatory feedback. |
| AGB-NFR-003 | Verb lookup, per-command `HasValidArguments`, preserved domain errors | Malformed/unknown syntax tests | PARTIAL | Current six-command vocabulary. |
| AGB-NFR-006 | `ICommand.DescribeInterruptedAttempt` implementations | `InterruptedCommands_KeepTheirNarrationAndSkipNormalEffects` | IMPLEMENTED—UNVERIFIED | Narration is command-sensitive. |
| AGB-NFR-005 | C# console application and xUnit solution | `dotnet build`, `dotnet test` | IMPLEMENTED—UNVERIFIED | Run the commands to record results. |
