using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Framework.Replication.EnumItem;

namespace Models.References.ClanBattle
{
	public class ClanBattleLeftReason : EnumItem
	{
		private static readonly Enum<ClanBattleLeftReason> _enum;

		[CompilerGenerated]
		private static readonly ClanBattleLeftReason _003CDead_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly ClanBattleLeftReason _003CFlee_003Ek__BackingField;

		public static ReadOnlyEnum<ClanBattleLeftReason> Enum
		{
			get
			{
				return null;
			}
		}

		public static ClanBattleLeftReason Dead
		{
			[CompilerGenerated]
			get
			{
				return _003CDead_003Ek__BackingField;
			}
		}

		public static ClanBattleLeftReason Flee
		{
			[CompilerGenerated]
			get
			{
				return _003CFlee_003Ek__BackingField;
			}
		}

		private ClanBattleLeftReason(string id)
			: base(null, 0)
		{
		}
	}
}
