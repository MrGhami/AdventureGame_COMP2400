using System;
using System.Collections.Generic;
using System.Linq;

namespace AdventureGame;

/// <summary>
/// BONUS: MAP draws the rooms the Player has already visited as an ASCII grid.
/// Positions are derived from the Room graph (NORTH is up, EAST is right),
/// so the map never stores a second copy of the dungeon layout.
/// </summary>
public class MapCommand : ICommand
{
	private const int NameWidth = 11;
	private const int CellWidth = NameWidth + 2;

	public string Verb => ICommand.MAP;

	public bool HasValidArguments(string[] words, out string message)
	{
		if (words.Length == 1)
		{
			message = string.Empty;
			return true;
		}

		message = $"{Verb} takes no arguments.";
		return false;
	}

	public void Execute(Player player, string target)
	{
		foreach (string line in BuildMap(player))
		{
			Console.WriteLine(line);
		}
	}

	public string DescribeInterruptedAttempt()
	{
		return "You unfold your map in the darkness. Something else is reading it over your shoulder.";
	}

	public static IReadOnlyList<string> BuildMap(Player player)
	{
		Dictionary<Room, (int X, int Y)> positions = LayOutVisitedRooms(player);

		int minX = positions.Values.Min(p => p.X);
		int maxX = positions.Values.Max(p => p.X);
		int minY = positions.Values.Min(p => p.Y);
		int maxY = positions.Values.Max(p => p.Y);

		Room? RoomAt(int x, int y) =>
			positions.FirstOrDefault(entry => entry.Value == (x, y)).Key;

		List<string> lines = new List<string> { "Map of explored rooms (@ = you are here):" };

		for (int y = minY; y <= maxY; y++)
		{
			string cells = string.Empty;
			string links = string.Empty;

			for (int x = minX; x <= maxX; x++)
			{
				Room? room = RoomAt(x, y);
				cells += room is null ? new string(' ', CellWidth) : FormatCell(room, player);

				if (x < maxX)
				{
					Room? east = RoomAt(x + 1, y);
					bool connected = room is not null && east is not null && ReferenceEquals(room.East, east);
					cells += connected ? "---" : "   ";
				}

				Room? south = RoomAt(x, y + 1);
				bool linkedSouth = room is not null && south is not null && ReferenceEquals(room.South, south);
				links += (linkedSouth ? new string(' ', CellWidth / 2) + "|" + new string(' ', CellWidth - CellWidth / 2 - 1) : new string(' ', CellWidth)) + "   ";
			}

			lines.Add(cells.TrimEnd());

			if (y < maxY)
			{
				lines.Add(links.TrimEnd());
			}
		}

		return lines;
	}

	private static Dictionary<Room, (int X, int Y)> LayOutVisitedRooms(Player player)
	{
		Dictionary<Room, (int X, int Y)> positions = new Dictionary<Room, (int X, int Y)>(ReferenceEqualityComparer.Instance);
		Queue<Room> pending = new Queue<Room>();
		Room start = player.VisitedRooms[0];
		positions[start] = (0, 0);
		pending.Enqueue(start);

		while (pending.Count > 0)
		{
			Room room = pending.Dequeue();
			(int x, int y) = positions[room];

			foreach ((string direction, int dx, int dy) in new[]
			{
				(Room.NORTH, 0, -1), (Room.SOUTH, 0, 1), (Room.EAST, 1, 0), (Room.WEST, -1, 0)
			})
			{
				Room? neighbor = room.GetNeighbor(direction);
				(int X, int Y) spot = (x + dx, y + dy);

				if (neighbor is null || !player.HasVisited(neighbor) || positions.ContainsKey(neighbor) ||
					positions.ContainsValue(spot))
				{
					continue;
				}

				positions[neighbor] = spot;
				pending.Enqueue(neighbor);
			}
		}

		return positions;
	}

	private static string FormatCell(Room room, Player player)
	{
		string label = (ReferenceEquals(room, player.CurrentRoom) ? "@" : string.Empty) + room.Name;

		if (label.Length > NameWidth)
		{
			label = label.Substring(0, NameWidth);
		}

		int left = (NameWidth - label.Length) / 2;
		return "[" + label.PadLeft(left + label.Length).PadRight(NameWidth) + "]";
	}
}
