# GDD Requirement Traceability Matrix

GDD version: 1.7.0 (Revision 2026.11.30.8)

| Requirement | Implementation / Artifact | Verification / Evidence | Status | Notes |
| --- | --- | --- | --- | --- |
| AGB-FR-001 | Inherited Room/Player operations; GO and LOOK command classes | Movement and console regression scenarios | PARTIAL | Blocked doors are later requirements. |
| AGB-FR-002 | `HasLight`, `ShowRoom(Player)`, GO/LOOK display calls | Captured *Archive* output with carried and dropped active *Lamp* | IMPLEMENTED—UNVERIFIED | Both inventory and current-room *Lamp*s contribute illumination. |
| AGB-FR-003 | Existing `Player.TryMove` with return tracking | Movement test; lit-room failure and retreat scenarios | PARTIAL | Doors and blocked passages are later requirements. |
| AGB-FR-004 | Existing `Player.TryMove` with return tracking | Movement test; lit-room failure and retreat scenarios | PARTIAL | Doors and blocked passages are later requirements. |
| AGB-FR-005 | `HasLight`, `ShowRoom(Player)`, GO/LOOK display calls | Captured *Archive* output with carried and dropped active *Lamp* | IMPLEMENTED—UNVERIFIED | Both inventory and current-room *Lamp*s contribute illumination. |
| AGB-FR-006 | Inline reactivation exception and centralized *Grue* branch | Reactivation with LOOK, unsafe USE, malformed USE, and SOUTH retreat after switch-off | IMPLEMENTED—UNVERIFIED | Light is checked before exceptional action tests. |
| AGB-FR-007 | `Lamp.Toggle`, `Player.FindItem`, `UseCommand` | On/off, dropped-*Lamp* illumination and recovery assertions | IMPLEMENTED—UNVERIFIED | *Lamp* must be carried to toggle, not to emit light. |
| AGB-FR-008 | Inherited transfer methods and one *Lamp* instance | Reference-identity tests and TAKE/DROP scenarios | IMPLEMENTED—UNVERIFIED | Transfers preserve *Lamp* identity and switch state. |
| AGB-FR-009 | Inherited transfer methods and one *Lamp* instance | Reference-identity tests and TAKE/DROP scenarios | IMPLEMENTED—UNVERIFIED | Transfers preserve *Lamp* identity and switch state. |
| AGB-FR-010 | Inherited transfer methods and one *Lamp* instance | Reference-identity tests and TAKE/DROP scenarios | IMPLEMENTED—UNVERIFIED | Transfers preserve *Lamp* identity and switch state. |
| AGB-FR-011 | Inherited transfer methods and one *Lamp* instance | Reference-identity tests and TAKE/DROP scenarios | IMPLEMENTED—UNVERIFIED | Transfers preserve *Lamp* identity and switch state. |
| AGB-FR-012 | USE grammar and *Lamp*-specific operation | Normal unsupported-USE, uncarried-target, and absent-target checks | PARTIAL | Potion and Weapon use effects remain outside this lesson. |
| AGB-FR-013 | USE grammar and *Lamp*-specific operation | Normal unsupported-USE, uncarried-target, and absent-target checks | PARTIAL | Potion and Weapon use effects remain outside this lesson. |
| AGB-FR-024 | Grue defeat exits the command loop | `GrueCommandTests` fatal movement and TAKE paths | PARTIAL | Other causes of defeat not yet introduced. |
| AGB-FR-025 | `QUIT` retained in `Program.Main` | Quit and EOF scenarios | IMPLEMENTED—UNVERIFIED | Same voluntary end-of-session behavior. |
| AGB-RULE-001 | Inherited transfer methods and one *Lamp* instance | Reference-identity tests and TAKE/DROP scenarios | IMPLEMENTED—UNVERIFIED | Transfers preserve *Lamp* identity and switch state. |
| AGB-RULE-002 | Inherited transfer methods and one *Lamp* instance | Reference-identity tests and TAKE/DROP scenarios | IMPLEMENTED—UNVERIFIED | Transfers preserve *Lamp* identity and switch state. |
| AGB-RULE-003 | Inherited transfer methods and one *Lamp* instance | Reference-identity tests and TAKE/DROP scenarios | IMPLEMENTED—UNVERIFIED | Transfers preserve *Lamp* identity and switch state. |
| AGB-RULE-004 | USE grammar and *Lamp*-specific operation | Normal unsupported-USE, uncarried-target, and absent-target checks | PARTIAL | Potion and Weapon use effects remain outside this lesson. |
| AGB-RULE-005 | USE grammar and *Lamp*-specific operation | Normal unsupported-USE, uncarried-target, and absent-target checks | PARTIAL | Potion and Weapon use effects remain outside this lesson. |
| AGB-NFR-001 | Console command loop | Manual command scenarios | IMPLEMENTED—UNVERIFIED | Text interface. |
| AGB-NFR-002 | USE feedback and `DescribeInterruptedAttempt` | Input, narrative, and precedence tests | PARTIAL | The game still implements a subset of final commands and outcomes. |
| AGB-NFR-003 | USE feedback and `DescribeInterruptedAttempt` | Input, narrative, and precedence tests | PARTIAL | The game still implements a subset of final commands and outcomes. |
| AGB-NFR-005 | Existing application and test solution | `dotnet build`, `dotnet test`, `dotnet run` steps | PARTIAL | Final repository delivery is a course-end requirement. |
| AGB-NFR-006 | USE feedback and `DescribeInterruptedAttempt` | Input, narrative, and precedence tests | PARTIAL | The game still implements a subset of final commands and outcomes. |
