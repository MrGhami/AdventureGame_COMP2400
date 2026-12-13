using System;
using System.IO;
using Xunit;

namespace AdventureGame.Tests;

[Collection("Console I/O")]
public class FinalDungeonTests
{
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

	[Fact]
	public void UnlockedClosedDoor_BlocksUntilOpenedWithoutAKey()
	{
		string output = Play("GO EAST", "GO SOUTH", "OPEN WOODEN DOOR", "GO SOUTH", "LOOK", "GO NORTH", "QUIT");

		int blocked = output.IndexOf("The Wooden Door is closed. You cannot pass.", StringComparison.Ordinal);
		int opened = output.IndexOf("You open the Wooden Door.", StringComparison.Ordinal);
		int entered = output.IndexOf("You move SOUTH to Chapel.", StringComparison.Ordinal);
		int returned = output.IndexOf("You move NORTH to Gallery.", StringComparison.Ordinal);
		Assert.True(blocked >= 0);
		Assert.True(opened > blocked);
		Assert.True(entered > opened);
		Assert.True(returned > entered);
		Assert.Contains("SOUTH door: Wooden Door (closed)", output);
		Assert.Contains("NORTH door: Wooden Door (open)", output);
		Assert.Contains("Items: Lantern", output);
	}

	[Fact]
	public void DarkCrypt_OtherAvailableExitIsFatalButEntryRouteIsSafe()
	{
		string fatal = Play("GO SOUTH", "GO EAST", "QUIT");
		Assert.Contains("It is dark. You cannot see the room or its contents.", fatal);
		Assert.Contains("A Grue devours you. You have been defeated.", fatal);
		Assert.DoesNotContain("You move EAST to Chapel.", fatal);
		Assert.DoesNotContain("You leave the dungeon.", fatal);

		string safe = Play("GO SOUTH", "GO NORTH", "QUIT");
		Assert.Contains("You move NORTH to Entrance.", safe);
		Assert.DoesNotContain("A Grue devours you.", safe);
		Assert.Contains("You leave the dungeon.", safe);
	}

	[Fact]
	public void ActiveLampInAnotherRoom_DoesNotIlluminateTheCrypt()
	{
		string output = Play("GO EAST", "TAKE LAMP", "USE LAMP", "GO WEST", "DROP LAMP", "GO SOUTH", "GO NORTH", "QUIT");
		int dropped = output.IndexOf("You drop the Lamp.", StringComparison.Ordinal);
		int crypt = output.IndexOf("You move SOUTH to Crypt.", dropped, StringComparison.Ordinal);
		int dark = output.IndexOf("It is dark. You cannot see the room or its contents.", crypt, StringComparison.Ordinal);
		Assert.True(dropped >= 0 && crypt > dropped && dark > crypt);
		Assert.DoesNotContain("A cold crypt lined with silent stone tombs.", output);
		Assert.Contains("You leave the dungeon.", output);
	}

	[Theory]
	[InlineData("TAKE LANTERN")]
	[InlineData("USE LANTERN")]
	public void DroppedSwitchedOffLampInDarkness_DoesNotProtectTakeOrUse(string attempt)
	{
		string output = Play(
			"GO EAST", "TAKE LAMP", "USE LAMP", "OPEN WOODEN DOOR", "GO SOUTH",
			"TAKE LANTERN", "GO WEST", "DROP LANTERN", "GO EAST", "USE LAMP",
			"GO WEST", attempt, "QUIT");

		int dropped = output.IndexOf("You drop the Lantern.", StringComparison.Ordinal);
		int off = output.IndexOf("The Lamp is now off.", dropped, StringComparison.Ordinal);
		int dark = output.IndexOf("It is dark.", off, StringComparison.Ordinal);
		int grue = output.IndexOf("A Grue devours you. You have been defeated.", dark, StringComparison.Ordinal);
		Assert.True(dropped >= 0 && off > dropped && dark > off && grue > dark);
		string afterDarkness = output.Substring(dark);
		Assert.DoesNotContain("You take the Lantern.", afterDarkness);
		Assert.DoesNotContain("The Lantern is now on.", afterDarkness);
		Assert.DoesNotContain("You are not carrying LANTERN.", afterDarkness);
		Assert.DoesNotContain("You leave the dungeon.", output);
	}
}
