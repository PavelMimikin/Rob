using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using References.Attributes;

namespace Models.References.Battle
{
	[BinarySerializable]
	public class PlayerRolesConfig
	{
		[CompilerGenerated]
		private readonly Func<PlayerRoleDescription> _003CSettlerFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<PlayerRoleDescription> _003CCitizenFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<PlayerRoleDescription> _003CRobberFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<PlayerRoleDescription> _003CCopFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<PlayerRoleDescription> _003CClanBattleMemberFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<PlayerRoleDescription> _003CPrisonerFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<PlayerRoleDescription> _003CHubberFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Lazy<IReadOnlyDictionary<PlayerRoleDescription, HashSet<PlayerRoleDescription>>> _003CCharacterHitRulesLazy_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Lazy<IReadOnlyDictionary<PlayerRoleDescription, PlayerRoleDescription>> _003CChangeRoleRulesLazy_003Ek__BackingField;

		public Func<PlayerRoleDescription> SettlerFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CSettlerFunc_003Ek__BackingField;
			}
		}

		public PlayerRoleDescription Settler
		{
			get
			{
				return null;
			}
		}

		public Func<PlayerRoleDescription> CitizenFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CCitizenFunc_003Ek__BackingField;
			}
		}

		public PlayerRoleDescription Citizen
		{
			get
			{
				return null;
			}
		}

		public Func<PlayerRoleDescription> RobberFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CRobberFunc_003Ek__BackingField;
			}
		}

		public PlayerRoleDescription Robber
		{
			get
			{
				return null;
			}
		}

		public Func<PlayerRoleDescription> CopFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CCopFunc_003Ek__BackingField;
			}
		}

		public PlayerRoleDescription Cop
		{
			get
			{
				return null;
			}
		}

		public Func<PlayerRoleDescription> ClanBattleMemberFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CClanBattleMemberFunc_003Ek__BackingField;
			}
		}

		public PlayerRoleDescription ClanBattleMember
		{
			get
			{
				return null;
			}
		}

		public Func<PlayerRoleDescription> PrisonerFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CPrisonerFunc_003Ek__BackingField;
			}
		}

		public PlayerRoleDescription Prisoner
		{
			get
			{
				return null;
			}
		}

		public Func<PlayerRoleDescription> HubberFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CHubberFunc_003Ek__BackingField;
			}
		}

		public PlayerRoleDescription Hubber
		{
			get
			{
				return null;
			}
		}

		public Lazy<IReadOnlyDictionary<PlayerRoleDescription, HashSet<PlayerRoleDescription>>> CharacterHitRulesLazy
		{
			[CompilerGenerated]
			get
			{
				return _003CCharacterHitRulesLazy_003Ek__BackingField;
			}
		}

		public IReadOnlyDictionary<PlayerRoleDescription, HashSet<PlayerRoleDescription>> CharacterHitRules
		{
			get
			{
				return null;
			}
		}

		public Lazy<IReadOnlyDictionary<PlayerRoleDescription, PlayerRoleDescription>> ChangeRoleRulesLazy
		{
			[CompilerGenerated]
			get
			{
				return _003CChangeRoleRulesLazy_003Ek__BackingField;
			}
		}

		public IReadOnlyDictionary<PlayerRoleDescription, PlayerRoleDescription> ChangeRoleRules
		{
			get
			{
				return null;
			}
		}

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
}
