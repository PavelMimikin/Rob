using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Framework.Replication.EnumItem;

namespace Models.References.Container
{
	public class UnlockStateDescription : EnumItem
	{
		private static readonly Enum<UnlockStateDescription> _enum;

		[CompilerGenerated]
		private static readonly UnlockStateDescription _003CLocked_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly UnlockStateDescription _003CUnlocked_003Ek__BackingField;

		public static ReadOnlyEnum<UnlockStateDescription> Enum
		{
			get
			{
				return null;
			}
		}

		public static UnlockStateDescription Locked
		{
			[CompilerGenerated]
			get
			{
				return _003CLocked_003Ek__BackingField;
			}
		}

		public static UnlockStateDescription Unlocked
		{
			[CompilerGenerated]
			get
			{
				return _003CUnlocked_003Ek__BackingField;
			}
		}

		private UnlockStateDescription(string id)
			: base(null, 0)
		{
		}
	}
}
