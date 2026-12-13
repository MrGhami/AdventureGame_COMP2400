using System;
using System.IO;
using Xunit;

namespace AdventureGame.Tests;

[Collection("Console I/O")]
public class MapCommandTests
{
	[Fact]
	public void Player_RecordsEachVisitedRoomOnceAndOnlyAfterSuccessfulMoves()
	{
		var (entrance, gallery, archive) = RoomTests.CreateDungeon();
		Player player = new Player(entrance);

		Assert.Same(entrance, Assert.Single(player.VisitedRooms));
		Assert.False(player.TryMove(Room.NORTH, out _));
		Assert.Single(player.VisitedRooms);
		Assert.True(player.TryMove(Room.EAST, out _));
		Assert.True(player.TryMove(Room.WEST, out _));
		Assert.True(player.TryMove(Room.EAST, out _));
		Assert.Equal(2, player.VisitedRooms.Count);
		Assert.True(player.HasVisited(gallery));
		Assert.False(player.HasVisited(archive));
	}

	[Fact]
	public void BuildMap_DrawsOnlyVisitedRoomsWithConnectionsAndCurrentMarker()
	{
		var (entrance, _, _) = RoomTests.CreateDungeon();
		Player player = new Player(entrance);
		Assert.True(player.TryMove(Room.EAST, out _));
		Assert.True(player.TryMove(Room.NORTH, out _));

		string map = string.Join(Environment.NewLine, MapCommand.BuildMap(player));

		Assert.Contains("[ Entrance  ]---[  Gallery  ]", map);
		Assert.Contains("[ @Archive  ]", map);
		Assert.Contains("|", map);
		Assert.True(map.IndexOf("@Archive", StringComparison.Ordinal) < map.IndexOf("Entrance", StringComparison.Ordinal));
	}

	[Fact]
	public void BuildMap_HidesUnvisitedRooms()
	{
		var (entrance, _, _) = RoomTests.CreateDungeon();
		Player player = new Player(entrance);

		string map = string.Join(Environment.NewLine, MapCommand.BuildMap(player));

		Assert.Contains("[ @Entrance ]", map);
		Assert.DoesNotContain("Gallery", map);
		Assert.DoesNotContain("Archive", map);
	}

	[Fact]
	public void MapCommand_ValidatesSyntaxAndFollowsTheGrueRule()
	{
		ICommand command = new MapCommand();
		Assert.Equal(ICommand.MAP, command.Verb);
		Assert.True(command.HasValidArguments(new[] { "MAP" }, out _));
		Assert.False(command.HasValidArguments(new[] { "MAP", "NOW" }, out string error));
		Assert.Equal("MAP takes no arguments.", error);

		string lit = Play("GO EAST", "map", "QUIT");
		Assert.Contains("Map of explored rooms", lit);
		Assert.Contains("[ @Gallery  ]", lit);

		string malformed = Play("GO EAST", "GO NORTH", "MAP NOW", "GO SOUTH", "QUIT");
		Assert.Contains("MAP takes no arguments.", malformed);
		Assert.DoesNotContain("A Grue devours you.", malformed);

		string dark = Play("GO EAST", "GO NORTH", "MAP", "QUIT");
		Assert.Contains("You unfold your map in the darkness.", dark);
		Assert.Contains("A Grue devours you. You have been defeated.", dark);
		Assert.DoesNotContain("Map of explored rooms", dark);
	}

	private static string Play(params string[] commands)
	{
		TextReader originalInput = Console.In;
		TextWriter originalOutput = Console.Out;
		using StringReader input = new StringReader(string.Join(Environment.NewLine, commands));
		using StringWriter output = new StringWriter();

		try
		{
			Console.SetIn(input);
			Console.SetOut(output);
			Program.Main();
		}
		finally
		{
			Console.SetIn(originalInput);
			Console.SetOut(originalOutput);
		}

		return output.ToString();
	}
}
