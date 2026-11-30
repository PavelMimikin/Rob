using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Framework.Replication.EnumItem;

namespace Models.References
{
	public class BattleUserTypeDescription : EnumItem
	{
		private static readonly Enum<BattleUserTypeDescription> _enum;

		[CompilerGenerated]
		private static readonly BattleUserTypeDescription _003CPlayer_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly BattleUserTypeDescription _003CObserver_003Ek__BackingField;

		public static ReadOnlyEnum<BattleUserTypeDescription> Enum
		{
			get
			{
				return null;
			}
		}

		public static BattleUserTypeDescription Player
		{
			[CompilerGenerated]
			get
			{
				return _003CPlayer_003Ek__BackingField;
			}
		}

		public static BattleUserTypeDescription Observer
		{
			[CompilerGenerated]
			get
			{
				return _003CObserver_003Ek__BackingField;
			}
		}

		private BattleUserTypeDescription(string id)
			: base(null, 0)
		{
		}
	}
}
