using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Framework.Replication.EnumItem;

namespace Models.References.Input
{
	public class LeftShoulderViewInputDescription : EnumItem
	{
		private static readonly Enum<LeftShoulderViewInputDescription> _enum;

		[CompilerGenerated]
		private static readonly LeftShoulderViewInputDescription _003CEnable_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly LeftShoulderViewInputDescription _003CDisable_003Ek__BackingField;

		public static ReadOnlyEnum<LeftShoulderViewInputDescription> Enum
		{
			get
			{
				return null;
			}
		}

		public static LeftShoulderViewInputDescription Enable
		{
			[CompilerGenerated]
			get
			{
				return _003CEnable_003Ek__BackingField;
			}
		}

		public static LeftShoulderViewInputDescription Disable
		{
			[CompilerGenerated]
			get
			{
				return _003CDisable_003Ek__BackingField;
			}
		}

		private LeftShoulderViewInputDescription(string id)
			: base(null, 0)
		{
		}
	}
}
