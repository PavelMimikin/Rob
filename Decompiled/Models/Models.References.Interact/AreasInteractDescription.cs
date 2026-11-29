using System.Collections.Generic;
using Models.MathUtils;

namespace Models.References.Interact;

public sealed class AreasInteractDescription : InteractDescription
{
	public IReadOnlyList<OBB> Areas { get; }

	public AreasInteractDescription(IReadOnlyList<OBB> areas)
	{
	}
}
