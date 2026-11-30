using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Framework.Replication.EnumItem;

namespace Models.References.ClanBattle
{
	public class ClanBattleTeamDescription : EnumItem
	{
		private static readonly Enum<ClanBattleTeamDescription> _enum;

		[CompilerGenerated]
		private static readonly ClanBattleTeamDescription _003CAttacker_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly ClanBattleTeamDescription _003CDefender_003Ek__BackingField;

		public static ReadOnlyEnum<ClanBattleTeamDescription> Enum
		{
			get
			{
				return null;
			}
		}

		public static ClanBattleTeamDescription Attacker
		{
			[CompilerGenerated]
			get
			{
				return _003CAttacker_003Ek__BackingField;
			}
		}

		public static ClanBattleTeamDescription Defender
		{
			[CompilerGenerated]
			get
			{
				return _003CDefender_003Ek__BackingField;
			}
		}

		private ClanBattleTeamDescription(string id)
			: base(null, 0)
		{
		}

		public static ClanBattleTeamDescription GetOtherTeam(ClanBattleTeamDescription team)
		{
			return null;
		}
	}
}
