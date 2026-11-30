using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Framework.Replication.EnumItem;

namespace Models.References
{
	public class UserBattleStateDescription : EnumItem
	{
		private static readonly Enum<UserBattleStateDescription> _enum;

		[CompilerGenerated]
		private static readonly UserBattleStateDescription _003CJoining_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly UserBattleStateDescription _003CIn_003Ek__BackingField;

		public static ReadOnlyEnum<UserBattleStateDescription> Enum
		{
			get
			{
				return null;
			}
		}

		public static UserBattleStateDescription Joining
		{
			[CompilerGenerated]
			get
			{
				return _003CJoining_003Ek__BackingField;
			}
		}

		public static UserBattleStateDescription In
		{
			[CompilerGenerated]
			get
			{
				return _003CIn_003Ek__BackingField;
			}
		}

		private UserBattleStateDescription(string id)
			: base(null, 0)
		{
		}
	}
}
