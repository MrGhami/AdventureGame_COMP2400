# GDD Requirement Traceability Matrix

GDD version: 1.7.0 (Revision 2026.11.30.8)

| Requirement | Implementation / Artifact | Verification / Evidence | Status | Notes |
| --- | --- | --- | --- | --- |
| AGB-FR-001 | Workshop, validated reciprocal `Room.Connect`, inherited `TryMove` | Initial-null, reciprocal-identity, before/after GO, and post-interaction Door travel checks | IMPLEMENTED—UNVERIFIED | Connection creation is delegated to Room; existing movement and Door checks remain. |
| AGB-FR-002 | Workshop, validated reciprocal `Room.Connect`, inherited `TryMove` | Initial-null, reciprocal-identity, before/after GO, and post-interaction Door travel checks | IMPLEMENTED—UNVERIFIED | Connection creation is delegated to Room; existing movement and Door checks remain. |
| AGB-FR-003 | Door-aware, Goblin-aware `Player.TryMove` | Blocked location and direction; post-retreat NORTH assertions | IMPLEMENTED—UNVERIFIED | Current lesson's movement slice only. |
| AGB-FR-004 | Door-aware, Goblin-aware `Player.TryMove` | Blocked location and direction; post-retreat NORTH assertions | IMPLEMENTED—UNVERIFIED | Current lesson's movement slice only. |
| AGB-FR-005 | Guarded room display; existing command-start Grue logic | Player-based dark-room display and Grue regression tests | IMPLEMENTED—UNVERIFIED | Creature details remain concealed without illumination. |
| AGB-FR-006 | Guarded room display; existing command-start Grue logic | Player-based dark-room display and Grue regression tests | IMPLEMENTED—UNVERIFIED | Creature details remain concealed without illumination. |
| AGB-FR-007 | `Lamp.Toggle`, `Player.FindItem`, `UseCommand` | On/off, dropped-*Lamp* illumination and recovery assertions | IMPLEMENTED—UNVERIFIED | *Lamp* must be carried to toggle, not to emit light. |
| AGB-FR-008 | Inherited transfer methods and one *Lamp* instance | Reference-identity tests and TAKE/DROP scenarios | IMPLEMENTED—UNVERIFIED | Transfers preserve *Lamp* identity and switch state. |
| AGB-FR-009 | Inherited transfer methods and one *Lamp* instance | Reference-identity tests and TAKE/DROP scenarios | IMPLEMENTED—UNVERIFIED | Transfers preserve *Lamp* identity and switch state. |
| AGB-FR-010 | Inherited transfer methods and one *Lamp* instance | Reference-identity tests and TAKE/DROP scenarios | IMPLEMENTED—UNVERIFIED | Transfers preserve *Lamp* identity and switch state. |
| AGB-FR-011 | Inherited transfer methods and one *Lamp* instance | Reference-identity tests and TAKE/DROP scenarios | IMPLEMENTED—UNVERIFIED | Transfers preserve *Lamp* identity and switch state. |
| AGB-FR-012 | USE grammar and *Lamp*-specific operation | Normal unsupported-USE, uncarried-target, and absent-target checks | PARTIAL | Potion and Weapon use effects remain outside this lesson. |
| AGB-FR-013 | USE grammar and *Lamp*-specific operation | Normal unsupported-USE, uncarried-target, and absent-target checks | PARTIAL | Potion and Weapon use effects remain outside this lesson. |
| AGB-FR-014 | `Door.IsLocked`, `Door.IsOpen`, guarded `TryOpen` | Locked-door direct tests and manual attempt | PARTIAL | Locked Door implemented; the required treasure chest is not yet present. |
| AGB-FR-015 | Compatible Item reference, `Door.TryOpen`, `OpenCommand` | Exact-key and non-consumption test; play path | PARTIAL | Door slice supports inventory checking and unlocking; the final chest is not yet implemented. |
| AGB-FR-016 | Unlocked and repeated Door opening | Unlocked-door and repeated-OPEN assertions | PARTIAL | Door slice implemented; other openable objects are not yet built. |
| AGB-FR-017 | Lever, `Room.PlaceLever`, `InteractCommand` | Direct state tests and console activation/repetition scenarios | IMPLEMENTED—UNVERIFIED | The Lever slice enables a previously unavailable passage. |
| AGB-FR-018 | `Room.Goblins`, `PlaceGoblin`, Workshop Goblin | Placement, unplaced direct-call, and visibility tests | PARTIAL | Current slice stores Goblins; broader creature variety remains. |
| AGB-FR-019 | `Goblin.GuardedDirection`, `FindGuard` | Registered, unplaced, remote, and unguarded cases | PARTIAL | Grue remains distinct; Goblin removal follows with Weapon. |
| AGB-FR-020 | `Player.ReceiveGoblinAttack`, `Goblin.TryBlockPassage` | First and repeated `GO EAST`, state assertions | PARTIAL | Wounding and defeat implemented; defeated-Goblin passage behavior is deferred. |
| AGB-FR-024 | `Player.IsDefeated`, Program post-command termination | Fatal console test and inherited Grue tests | IMPLEMENTED—UNVERIFIED | Fatal Goblin path and existing Grue path end play. |
| AGB-FR-025 | `QUIT` retained in `Program.Main` | Quit and EOF scenarios | IMPLEMENTED—UNVERIFIED | Same voluntary end-of-session behavior. |
| AGB-RULE-001 | Lever placement guard, derived `IsActivated`, persistent Room links | Local lookup, remote rejection, duplicate-name rejection, activation, and repeated-interaction checks | IMPLEMENTED—UNVERIFIED | Workshop is not recreated; connected Room identities persist. |
| AGB-RULE-002 | Inherited transfer methods and one *Lamp* instance | Reference-identity tests and TAKE/DROP scenarios | IMPLEMENTED—UNVERIFIED | Transfers preserve *Lamp* identity and switch state. |
| AGB-RULE-003 | Player condition and clear encounter messages | Wounded retreat and malformed-command regressions | PARTIAL | Persistent Player condition is added; full-game rules remain in progress. |
| AGB-RULE-004 | INTERACT syntax and unsupported-target feedback | Grammar and normal-failure checks | PARTIAL | Additional capabilities of the completed game remain unfinished. |
| AGB-RULE-005 | USE grammar and *Lamp*-specific operation | Normal unsupported-USE, uncarried-target, and absent-target checks | PARTIAL | Potion and Weapon use effects remain outside this lesson. |
| AGB-NFR-001 | Console command loop | Manual command scenarios | IMPLEMENTED—UNVERIFIED | Text interface. |
| AGB-NFR-002 | Player condition and clear encounter messages | Wounded retreat and malformed-command regressions | PARTIAL | Persistent Player condition is added; full-game rules remain in progress. |
| AGB-NFR-003 | Player condition and clear encounter messages | Wounded retreat and malformed-command regressions | PARTIAL | Persistent Player condition is added; full-game rules remain in progress. |
| AGB-NFR-005 | Existing source and test projects | `dotnet build`, `dotnet test`, `dotnet run` steps | PARTIAL | Final repository delivery is a course-end requirement. |
| AGB-NFR-006 | Guarded room display; existing command-start Grue logic | Player-based dark-room display and Grue regression tests | IMPLEMENTED—UNVERIFIED | Creature details remain concealed without illumination. |
