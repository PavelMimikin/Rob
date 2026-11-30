using System;

namespace Game.Battle.Entities.BreakableEffect
{
	[Flags]
	public enum BreakableEffectBreakByType
	{
		None = 0,
		Melee = 1,
		Shot = 2,
		Grenade = 4
	}
}
