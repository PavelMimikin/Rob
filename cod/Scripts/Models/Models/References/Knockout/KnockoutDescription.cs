using System;
using System.Collections.Generic;
using Models.References.Battle;

namespace Models.References.Knockout
{
	public static class KnockoutDescription
	{
		public const long Duration = 60000L;

		public const int MaxHealth = 150;

		public const long ReviveDuration = 7000L;

		public const int ReviveHealth = 50;

		public const long DelayAfterReviveDuration = 1400L;

		public const long ImmobileDurationAfterEnteringKnockout = 1400L;

		public const long MobileKnockoutDuration = 58600L;

		public static readonly HashSet<ValueTuple<PlayerRoleDescription, PlayerRoleDescription>> RevivalRole;
	}
}
