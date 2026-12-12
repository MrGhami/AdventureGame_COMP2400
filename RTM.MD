# GDD Requirement Traceability Matrix

GDD version: 1.7.0 (Revision 2026.11.30.8)

| Requirement / Reference | Implementation / Artifact | Verification / Evidence | Status | Notes |
| --- | --- | --- | --- | --- |
| AGB-FR-001 | Inherited `Room.Connect` | Room-connection regression tests | IMPLEMENTED—UNVERIFIED | Three interconnected rooms remain available. |
| AGB-FR-002 | Extended `ShowRoom` | LOOK in the three visible sample rooms | PARTIAL | Dark-room visibility is not implemented. |
| AGB-FR-003 | Inherited `TryMove`, GO | Movement regression tests and manual route | PARTIAL | Ordinary exits work; closed-door blocking is not implemented. |
| AGB-FR-004 | Inherited `TryMove`, GO | Invalid-direction and absent-exit tests | PARTIAL | Doors and other blockers are not modeled. |
| AGB-FR-008 | `Room.Items`, `PlaceItem`, `ShowRoom` | Room-collection test; Gallery LOOK | IMPLEMENTED—UNVERIFIED | Several collectible items in one room. |
| AGB-FR-009 | `Player.TryTake`, TAKE branch | Transfer and rejection tests; manual TAKE | IMPLEMENTED—UNVERIFIED | Current-room item selection. |
| AGB-FR-010 | `Player.Inventory`, `ShowInventory` | Multi-item test; empty and populated INVENTORY | IMPLEMENTED—UNVERIFIED | Multi-item possession and display. |
| AGB-FR-011 | `Player.TryDrop`, `Room.PlaceItem`, DROP branch | Drop/retake test; manual route | IMPLEMENTED—UNVERIFIED | Transfer to the current room. |
| AGB-RULE-001 | Initial placement and transfer operations | Source/destination membership checks | PARTIAL | Cross-room setup duplicates are not prevented. |
| AGB-RULE-002 | `TryTake`, `TryDrop` | Transfer and rejection tests | IMPLEMENTED—UNVERIFIED | Successful operations move the original reference. |
| AGB-RULE-003 | Persistent room and player collections | Travel/drop/retake tests; manual route | PARTIAL | Item changes persist. |
| AGB-NFR-001 | Console command loop | Manual command scenarios | IMPLEMENTED—UNVERIFIED | Text interface. |
| AGB-NFR-002 | `TryTake`, `TryDrop`, console messages | Success and rejection scenarios | PARTIAL | Explanatory feedback. |
| AGB-NFR-003 | Input and target checks, EOF handling | Input tests; malformed-command scenarios | PARTIAL | Supported invalid commands and targets are handled. |
