using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Framework.Replication.EnumItem;

namespace Models.References
{
	public class UserTargetBattleDescription : EnumItem
	{
		private static readonly Enum<UserTargetBattleDescription> _enum;

		[CompilerGenerated]
		private static readonly UserTargetBattleDescription _003CHub_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly UserTargetBattleDescription _003CSelfSettlement_003Ek__BackingField;

		public static ReadOnlyEnum<UserTargetBattleDescription> Enum
		{
			get
			{
				return null;
			}
		}

		public bool IsHub
		{
			get
			{
				return false;
			}
		}

		public bool IsSelfSettlement
		{
			get
			{
				return false;
			}
		}

		public static UserTargetBattleDescription Hub
		{
			[CompilerGenerated]
			get
			{
				return _003CHub_003Ek__BackingField;
			}
		}

		public static UserTargetBattleDescription SelfSettlement
		{
			[CompilerGenerated]
			get
			{
				return _003CSelfSettlement_003Ek__BackingField;
			}
		}

		private UserTargetBattleDescription(string id)
			: base(null, 0)
		{
		}
	}
}
