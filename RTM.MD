# GDD Requirement Traceability Matrix

GDD version: 1.7.0 (Revision 2026.11.30.8)

| Requirement / Reference | Implementation / Artifact | Verification / Evidence | Status | Notes |
| --- | --- | --- | --- | --- |
| AGB-FR-001 | Room constructor and `Connect` graph | xUnit `RoomTests`, `RoomConnectionTests` | IMPLEMENTED—UNVERIFIED | Three-room dungeon slice |
| AGB-FR-002 | `ShowRoom(player.CurrentRoom)` on move and LOOK | Manual LOOK in Entrance, Gallery, Archive | PARTIAL | Visible-room slice |
| AGB-FR-003 | `Player.TryMove`, GO dispatch | xUnit `PlayerTests` round trip; manual commands | PARTIAL | Closed-door blocking pending |
| AGB-FR-004 | Missing-neighbor and invalid-direction handling | xUnit accepted/rejected-move tests; manual GO NORTH, GO UP | PARTIAL | Connected-room movement rejection |
| AGB-NFR-001–003 | Interactive console and input guards | xUnit `InputTests`; manual grammar and EOF scenarios | PARTIAL | Introductory command set |
| AGB-RULE-003 | Persistent `CurrentRoom` reference | xUnit room-identity and inspection tests | PARTIAL | Persistent location state |
