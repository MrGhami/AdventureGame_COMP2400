using Xunit;

namespace AdventureGame.Tests;

public class CreatureTests
{
	[Fact]
	public void Creature_IsAbstractAndGoblinSuppliesItsOwnDescription()
	{
		Assert.True(typeof(Creature).IsAbstract);

		Creature creature = new Goblin("Goblin", Room.EAST);
		Assert.Equal("Goblin", creature.Name);
		Assert.Equal("Goblin (guarding the EAST exit)", creature.Describe());
		Assert.IsAssignableFrom<Creature>(new Goblin("Cave Goblin", Room.NORTH));
	}
}
