# Adventure Game — COMP2400 Capstone

A text-based dungeon adventure written in C# (.NET 11) and built incrementally over ten guided lessons.
The player explores connected rooms, survives the darkness (and the Grue), unlocks doors, pulls a lever,
heals after a Goblin attack, defeats the Goblin, and wins by taking the Treasure from a locked chest.

- **Game requirements:** GDD v1.7.0 (Lesson 00)
- **Requirement traceability:** [`RTM.MD`](RTM.MD)
- **Demonstration scripts:** [`docs/demo`](docs/demo)

---

## 1. Prerequisites

| Tool | Version | Check |
| --- | --- | --- |
| .NET SDK | 11.0 or later | `dotnet --list-sdks` |
| Git | any recent version | `git --version` |

Both projects target `net11.0`. The test project uses xUnit; packages are restored from NuGet.

## 2. Clone, restore, build, test, and run

Run these commands from a terminal (Windows CMD, PowerShell, or a Unix shell):

```cmd
git clone https://github.com/MrGhami/AdventureGame_COMP2400.git
cd AdventureGame_COMP2400
dotnet restore
dotnet build
dotnet test
dotnet run --project src/AdventureGame
```

**Expected:** the build finishes with 0 errors, every test passes, and the game starts in the *Entrance*.

To replay a demonstration script without typing (Windows CMD or a Unix shell):

```cmd
dotnet run --project src/AdventureGame < docs/demo/run-a-successful-adventure.txt
```

## 3. How to play

Commands are case-insensitive. Object names may contain several words (`OPEN TREASURE CHEST`).

| Command | Meaning |
| --- | --- |
| `GO <direction>` | Move `NORTH`, `SOUTH`, `EAST`, or `WEST`. |
| `LOOK` | Describe the current room (if you can see it). |
| `TAKE <item>` / `DROP <item>` | Move an item between the room and your inventory. |
| `INVENTORY` | List what you carry. |
| `USE <item> [ON <target>]` | Use a carried item: `USE LAMP`, `USE POTION`, `USE WEAPON ON GOBLIN`. |
| `OPEN <object>` | Open a door or the treasure chest (a carried compatible key unlocks it). |
| `INTERACT <object>` | Operate a mechanism such as the lever. |
| `MAP` | **Bonus:** draw the rooms you have explored. |
| `QUIT` | Leave the game. |

### Rules worth knowing

- **Darkness:** *Archive* and *Crypt* are dark. In an unlit room, any recognized, well-formed action wakes the
  **Grue** and ends the game — except going back through the exit you came in, turning on a carried, switched-off
  lamp, or `QUIT`. Unknown or malformed commands are rejected safely.
- **Light:** a switched-on lamp lights the room it is in, whether you carry it or leave it on the floor.
- **Goblin:** guards the *Workshop* EAST exit. The first attempt wounds you, the second defeats you.
  A Potion heals you; `USE WEAPON ON GOBLIN` removes the Goblin.
- **Victory:** open the treasure chest with its key, then `TAKE TREASURE`.

### Dungeon layout

```text
                [ Archive * ]   [ Workshop  ]-G-[Inner Hall ]
                      |               L
[ Entrance  ]---[  Gallery  ]-I-[  Storage  ]
      |               W
[  Crypt *  ]---[  Chapel   ]

*  dark room
I  Iron Door (locked; its Iron Key is in Archive)
W  Wooden Door (unlocked, but closed)
L  passage that opens only after INTERACT LEVER
G  exit guarded by the Goblin
```

| Room | Contents |
| --- | --- |
| Entrance | Start (lit). |
| Gallery | Old Coin, Copper Ring, Lamp; Iron Door (EAST), Wooden Door (SOUTH). |
| Archive (dark) | Brass Token, Iron Key. |
| Chapel | Lantern (a second lamp). |
| Crypt (dark) | Empty; two exits, so it demonstrates the "wrong exit in darkness" rule. |
| Storage | Weapon, Lever. |
| Workshop | Potion, Goblin. |
| Inner Hall | Chest Key, Treasure Chest (holds the Treasure). |

### Shortest winning route

```text
GO EAST, TAKE LAMP, USE LAMP, GO NORTH, TAKE IRON KEY, GO SOUTH, OPEN IRON DOOR, GO EAST,
TAKE WEAPON, INTERACT LEVER, GO NORTH, USE WEAPON ON GOBLIN, GO EAST, TAKE CHEST KEY,
OPEN TREASURE CHEST, TAKE TREASURE
```

## 4. Baseline Demonstration Scenario (GDD §9)

Each file in [`docs/demo`](docs/demo) is a repeatable play-through. Terminal outcomes need separate runs.

| Run | File | GDD checklist covered |
| --- | --- | --- |
| A | `run-a-successful-adventure.txt` | §9.1 complete adventure and Victory; §9.5 world-state persistence; incompatible key, repeated lever, non-collectible lever, Weapon without/with unavailable target, Potion with a target (§9.4); `MAP` bonus. |
| B | `run-b-command-interaction.txt` | §9.4 mixed case, unknown verb, missing/unexpected argument, unsupported direction, malformed `USE`, uncarried item, Lamp with a target, unsupported action, already-open door; §9.6 `QUIT` in a lit room. |
| C | `run-c-darkness-safe.txt` | §9.2 dark entry and safe retreat, safe unknown/malformed commands, safe Lamp activation, turn off and back on, dropped active Lamp keeps light, uncarried `USE` fails normally, recovery keeps switch state, Lamp in another room does not help; §9.6 `QUIT` in darkness. |
| D1 | `run-d1-grue-unavailable-action.txt` | §9.2 well-formed but unavailable action in darkness (Grue). |
| D2 | `run-d2-grue-successful-action.txt` | §9.2 otherwise successful action in darkness (Grue before any state change). |
| D3 | `run-d3-grue-wrong-exit.txt` | §9.2 available exit that is not the entry route (Grue). |
| D4 / D5 | `run-d4-…`, `run-d5-…` | §9.2 `TAKE` / `USE` of a dropped, switched-off lamp in darkness (Grue). |
| E | `run-e-goblin-defeat.txt` | §9.3 Goblin wounds, then defeats the player. |

## 5. Design

### Class diagram

Relationship labels: `<|--` inheritance (is-a), `<|..` interface implementation, `-->` association (has a reference to).

```mermaid
classDiagram
	direction LR

	class ICommand {
		<<interface>>
		+Verb string
		+HasValidArguments(words, out message) bool
		+Execute(player, target)
		+DescribeInterruptedAttempt() string
	}
	class IOpenable {
		<<interface>>
		+Name string
		+TryOpen(player, out message) bool
	}
	class IInteractable {
		<<interface>>
		+Name string
		+Status string
		+TryInteract(out message) bool
	}
	class Creature {
		<<abstract>>
		+Name string
		+Describe() string*
	}
	class Item {
		+Name string
		+Description string
		+TryUse(player, target, out message) bool
	}
	class Lamp {
		+IsOn bool
		+Toggle(player) string
	}
	class Potion
	class Weapon
	class Goblin {
		+GuardedDirection string
		+TryBlockPassage(player, direction, out message) bool
	}
	class Door {
		+IsLocked bool
		+IsOpen bool
	}
	class TreasureChest {
		+IsLocked bool
		+IsOpen bool
		+ContainedTreasure Item
	}
	class Lever {
		+Source Room
		+Destination Room
		+IsActivated bool
	}
	class Room
	class Player {
		+CurrentRoom Room
		+Health PlayerHealth
		+Inventory
	}
	class Program {
		+Main()
		+HasLight(player) bool
		+ShowRoom(player)
	}

	Item <|-- Lamp : inherits
	Item <|-- Potion : inherits
	Item <|-- Weapon : inherits
	Creature <|-- Goblin : inherits

	ICommand <|.. GoCommand
	ICommand <|.. LookCommand
	ICommand <|.. TakeCommand
	ICommand <|.. DropCommand
	ICommand <|.. InventoryCommand
	ICommand <|.. UseCommand
	ICommand <|.. OpenCommand
	ICommand <|.. InteractCommand
	ICommand <|.. MapCommand
	IOpenable <|.. Door
	IOpenable <|.. TreasureChest
	IInteractable <|.. Lever

	Program --> "9" ICommand : dispatches
	Program --> Player : coordinates
	Player --> Room : CurrentRoom
	Player --> "*" Item : inventory
	Room --> "0..4" Room : neighbors
	Room --> "*" Item : items
	Room --> "0..4" Door : doors (shared by both sides)
	Room --> "*" IInteractable : mechanisms
	Room --> "*" Goblin : creatures
	Room --> "0..1" TreasureChest : chest
	Door --> "0..1" Item : required key
	TreasureChest --> Item : required key, contained treasure
	Lever --> Room : connects Source and Destination
```

### Responsibilities

| Class | Responsibility |
| --- | --- |
| `Program` | Reads input, finds the `ICommand`, validates syntax, applies the **Grue** rule once, executes, then checks defeat and Victory. |
| `ICommand` + 9 commands | One class per verb: argument grammar, normal effect, and the narration used if the Grue interrupts. |
| `Room` | Owns its exits, lighting, items, doors, mechanisms, creatures, and chest; validates every placement. |
| `Player` | Owns location, return direction, inventory, health, and visited rooms; changes them only through guarded methods. |
| `Item` → `Lamp`, `Potion`, `Weapon` | Each item decides what `USE` means (`virtual TryUse` / `override`). |
| `Door`, `TreasureChest` (`IOpenable`) | Each protects its own locked/open state; the chest releases the same Treasure object exactly once. |
| `Lever` (`IInteractable`) | Requests a new connection through `Room.Connect`; its status is derived from the room graph. |
| `Creature` → `Goblin` | Abstract base for creatures; the Goblin guards one exit and asks `Player` to change health. |

### Where to find each OOP concept

| Concept | Where to look |
| --- | --- |
| Encapsulation | `Player` (private setters, `TryMove`, `TryTake`, `TryRecoverWithPotion`), `Room.Connect`, `Door.TryOpen`, read-only collections (`AsReadOnly()`). |
| Inheritance | `Lamp`, `Potion`, `Weapon : Item` (constructor chaining with `base(...)`); `Goblin : Creature`. |
| Abstract class | `Creature` (abstract `Describe()`, protected constructor). |
| Interfaces | `ICommand`, `IOpenable`, `IInteractable`. |
| Polymorphism | `selected.Execute(...)` in `Program.Main`; `selectedItem.TryUse(...)` in `UseCommand`; `openable.TryOpen(...)` in `OpenCommand`; `interactable.TryInteract(...)` in `InteractCommand`. |
| Derived state | `Program.HasLight`, `Lever.IsActivated`, `Player.IsDefeated`, Victory via `player.Carries(treasure)`. |

## 6. Project structure

```text
AdventureGame.slnx
src/AdventureGame/          Game source (one class per file)
tests/AdventureGame.Tests/  xUnit tests (unit + console play-through tests)
docs/demo/                  Repeatable demonstration scripts
RTM.MD                      GDD requirement traceability matrix
README.MD                   This file
```

## 7. Development history

The game was developed one lesson at a time. Each lesson lives on its own branch and ends with a commit named
`Lesson NN: Implemented and Verified`:

| Branch | Lesson |
| --- | --- |
| `lesson-01` | Dungeon and Player |
| `lesson-02` | Items, Take, Drop, and Inventory |
| `lesson-03` | Darkness and the Grue |
| `lesson-04` | Command refactoring (`ICommand`) |
| `lesson-05` | Lamp (inheritance) |
| `lesson-06` | Doors, Keys, and Locks |
| `lesson-07` | Levers and world state |
| `lesson-08` | Goblins |
| `lesson-09` | Potions and Weapons (virtual `TryUse`) |
| `lesson-10` | Treasure Chest and Victory (`IOpenable`, `IInteractable`) |
| `final` / `main` | GDD baseline completion (Wooden Door, Chapel, Crypt, Lantern), abstract `Creature`, bonus `MAP`, documentation |

The repository's `.gitignore` excludes `bin/`, `obj/`, and IDE files; no secrets or build output are committed.
