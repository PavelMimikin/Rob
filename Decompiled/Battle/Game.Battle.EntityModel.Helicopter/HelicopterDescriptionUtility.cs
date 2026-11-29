using System.Collections.Generic;
using Models.References.Helicopter;

namespace Game.Battle.EntityModel.Helicopter;

public static class HelicopterDescriptionUtility
{
	public static IReadOnlyDictionary<HelicopterSlotDescription, IReadOnlyList<HelicopterDescription>> Skins { get; }

	static HelicopterDescriptionUtility()
	{
	}

	public static int IndexOf(HelicopterDescription car)
	{
		return 0;
	}
}
