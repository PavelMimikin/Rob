using System.Collections.Generic;
using Models.References.Battle;

namespace Models.ReferencesProject.Descriptions.Battle;

public static class PlayerRolesConfigs
{
	public static PlayerRolesConfig Default { get; }

	private static PlayerRolesConfig New(PlayerRoleDescription settler, PlayerRoleDescription citizen, PlayerRoleDescription robber, PlayerRoleDescription cop, PlayerRoleDescription clanBattleMember, PlayerRoleDescription prisoner, PlayerRoleDescription hubber, IReadOnlyDictionary<PlayerRoleDescription, HashSet<PlayerRoleDescription>> characterHitRules, IReadOnlyDictionary<PlayerRoleDescription, PlayerRoleDescription> changeRoleRules)
	{
		return null;
	}
}
