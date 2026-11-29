using System;
using System.Collections.Generic;
using References.Attributes;

namespace Models.References.Battle;

[BinarySerializable]
public class PlayerRolesConfig
{
	public Func<PlayerRoleDescription> SettlerFunc { get; }

	public PlayerRoleDescription Settler => null;

	public Func<PlayerRoleDescription> CitizenFunc { get; }

	public PlayerRoleDescription Citizen => null;

	public Func<PlayerRoleDescription> RobberFunc { get; }

	public PlayerRoleDescription Robber => null;

	public Func<PlayerRoleDescription> CopFunc { get; }

	public PlayerRoleDescription Cop => null;

	public Func<PlayerRoleDescription> ClanBattleMemberFunc { get; }

	public PlayerRoleDescription ClanBattleMember => null;

	public Func<PlayerRoleDescription> PrisonerFunc { get; }

	public PlayerRoleDescription Prisoner => null;

	public Func<PlayerRoleDescription> HubberFunc { get; }

	public PlayerRoleDescription Hubber => null;

	public Lazy<IReadOnlyDictionary<PlayerRoleDescription, HashSet<PlayerRoleDescription>>> CharacterHitRulesLazy { get; }

	public IReadOnlyDictionary<PlayerRoleDescription, HashSet<PlayerRoleDescription>> CharacterHitRules => null;

	public Lazy<IReadOnlyDictionary<PlayerRoleDescription, PlayerRoleDescription>> ChangeRoleRulesLazy { get; }

	public IReadOnlyDictionary<PlayerRoleDescription, PlayerRoleDescription> ChangeRoleRules => null;

	public PlayerRolesConfig(Func<PlayerRoleDescription> settlerFunc, Func<PlayerRoleDescription> citizenFunc, Func<PlayerRoleDescription> robberFunc, Func<PlayerRoleDescription> copFunc, Func<PlayerRoleDescription> clanBattleMemberFunc, Func<PlayerRoleDescription> prisonerFunc, Func<PlayerRoleDescription> hubberFunc, Lazy<IReadOnlyDictionary<PlayerRoleDescription, HashSet<PlayerRoleDescription>>> characterHitRulesLazy, Lazy<IReadOnlyDictionary<PlayerRoleDescription, PlayerRoleDescription>> changeRoleRulesLazy)
	{
	}

	public bool CheckHitCharacter(PlayerRoleDescription selfRole, PlayerRoleDescription targetRole)
	{
		return false;
	}

	public bool TryGetNewRole(PlayerRoleDescription oldRole, out PlayerRoleDescription newRole)
	{
		newRole = null;
		return false;
	}
}
