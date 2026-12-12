# GDD Requirement Traceability Matrix

GDD version: 1.7.0 (Revision 2026.11.30.8)

| Requirement / Reference | Implementation / Artifact | Verification / Evidence | Status | Notes |
| --- | --- | --- | --- | --- |
| AGB-FR-001 | Inherited `Room.Connect` | Room-connection regression tests | IMPLEMENTED—UNVERIFIED | Three interconnected rooms remain available. |
| AGB-FR-002 | Lit-room `ShowRoom`, guarded dark displays | Enter dark Archive; LOOK in Gallery | PARTIAL | Full visibility will include active light sources. |
| AGB-FR-003 | Existing `Player.TryMove` with return tracking | Movement test; lit-room failure and retreat scenarios | PARTIAL | Doors and blocked passages are later requirements. |
| AGB-FR-004 | Existing `Player.TryMove` with return tracking | Movement test; lit-room failure and retreat scenarios | PARTIAL | Doors and blocked passages are later requirements. |
| AGB-FR-005 | `Room.IsLit` and guarded `ShowRoom` | Dark entry and direct helper inspection | PARTIAL | Visibility without a Lamp; active illumination deferred. |
| AGB-FR-006 | `Player.ReturnDirection`, Grue phase before domain effects | `GrueCommandTests`; manual retreat and wrong-way GO | PARTIAL | No-Lamp hazard slice; Lamp exceptions remain. |
| AGB-FR-008 | `Room.Items`, `PlaceItem`, `ShowRoom` | Room-collection test; Gallery LOOK | IMPLEMENTED—UNVERIFIED | Several collectible items in one room. |
| AGB-FR-009 | `Player.TryTake`, TAKE branch | Transfer and rejection tests; manual TAKE | IMPLEMENTED—UNVERIFIED | Current-room item selection. |
| AGB-FR-010 | `Player.Inventory`, `ShowInventory` | Multi-item test; empty and populated INVENTORY | IMPLEMENTED—UNVERIFIED | Multi-item possession and display. |
| AGB-FR-011 | `Player.TryDrop`, `Room.PlaceItem`, DROP branch | Drop/retake test; manual route | IMPLEMENTED—UNVERIFIED | Transfer to the current room. |
| AGB-FR-024 | Grue defeat exits the command loop | `GrueCommandTests` fatal movement and TAKE paths | PARTIAL | Other causes of defeat not yet introduced. |
| AGB-FR-025 | `QUIT` and EOF end the loop | Manual QUIT/EOF scenarios | IMPLEMENTED—UNVERIFIED | Voluntary end of session. |
| AGB-RULE-001 | Initial placement and transfer operations | Source/destination membership checks | PARTIAL | Cross-room setup duplicates are not prevented. |
| AGB-RULE-002 | `TryTake`, `TryDrop` | Transfer and rejection tests | IMPLEMENTED—UNVERIFIED | Successful operations move the original reference. |
| AGB-RULE-003 | Persistent room and player collections | Travel/drop/retake tests; manual route | PARTIAL | Item changes persist. |
| AGB-NFR-001 | Console command loop | Manual command scenarios | IMPLEMENTED—UNVERIFIED | Text interface. |
| AGB-NFR-002 | `TryTake`, `TryDrop`, console messages | Success and rejection scenarios | PARTIAL | Explanatory feedback. |
| AGB-NFR-003 | Input and target checks, EOF handling | Input tests; malformed-command scenarios | PARTIAL | Supported invalid commands and targets are handled. |
| AGB-NFR-006 | `DescribeGrueEncounter` with command-sensitive text | GO, DROP and INVENTORY scenarios | IMPLEMENTED—UNVERIFIED | Exact wording is illustrative. |
