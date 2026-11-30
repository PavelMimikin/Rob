using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Framework.Replication.EnumItem;

namespace Models.References
{
	public class BattleStanceDescription : EnumItem
	{
		private static readonly Enum<BattleStanceDescription> _enum;

		[CompilerGenerated]
		private static readonly BattleStanceDescription _003CDisabled_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly BattleStanceDescription _003CWeapon_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly BattleStanceDescription _003CBoxing_003Ek__BackingField;

		public static ReadOnlyEnum<BattleStanceDescription> Enum
		{
			get
			{
				return null;
			}
		}

		public static BattleStanceDescription Disabled
		{
			[CompilerGenerated]
			get
			{
				return _003CDisabled_003Ek__BackingField;
			}
		}

		public static BattleStanceDescription Weapon
		{
			[CompilerGenerated]
			get
			{
				return _003CWeapon_003Ek__BackingField;
			}
		}

		public static BattleStanceDescription Boxing
		{
			[CompilerGenerated]
			get
			{
				return _003CBoxing_003Ek__BackingField;
			}
		}

		private BattleStanceDescription(string id)
			: base(null, 0)
		{
		}
	}
}
