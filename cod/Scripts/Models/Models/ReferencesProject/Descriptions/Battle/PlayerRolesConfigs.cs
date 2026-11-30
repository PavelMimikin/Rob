using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Models.References.Battle;

namespace Models.ReferencesProject.Descriptions.Battle
{
	public static class PlayerRolesConfigs
	{
		[CompilerGenerated]
		private static readonly PlayerRolesConfig _003CDefault_003Ek__BackingField;

		public static PlayerRolesConfig Default
		{
			[CompilerGenerated]
			get
			{
				return _003CDefault_003Ek__BackingField;
			}
		}

		private static PlayerRolesConfig New(PlayerRoleDescription settler, PlayerRoleDescription citizen, PlayerRoleDescription robber, PlayerRoleDescription cop, PlayerRoleDescription clanBattleMember, PlayerRoleDescription prisoner, PlayerRoleDescription hubber, IReadOnlyDictionary<PlayerRoleDescription, HashSet<PlayerRoleDescription>> characterHitRules, IReadOnlyDictionary<PlayerRoleDescription, PlayerRoleDescription> changeRoleRules)
		{
			return null;
		}
	}
}
