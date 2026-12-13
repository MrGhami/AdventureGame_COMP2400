using System;

namespace AdventureGame;

/// <summary>
/// Abstract base for every creature that can be placed in a Room.
/// It cannot be instantiated: each concrete creature must describe itself.
/// </summary>
public abstract class Creature
{
	public string Name { get; }

	protected Creature(string name)
	{
		Name = name;
	}

	public abstract string Describe();
}
