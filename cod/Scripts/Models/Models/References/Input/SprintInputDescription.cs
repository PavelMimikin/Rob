using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Framework.Replication.EnumItem;

namespace Models.References.Input
{
	public class SprintInputDescription : EnumItem
	{
		private static readonly Enum<SprintInputDescription> _enum;

		[CompilerGenerated]
		private static readonly SprintInputDescription _003CEnable_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly SprintInputDescription _003CDisable_003Ek__BackingField;

		public static ReadOnlyEnum<SprintInputDescription> Enum
		{
			get
			{
				return null;
			}
		}

		public static SprintInputDescription Enable
		{
			[CompilerGenerated]
			get
			{
				return _003CEnable_003Ek__BackingField;
			}
		}

		public static SprintInputDescription Disable
		{
			[CompilerGenerated]
			get
			{
				return _003CDisable_003Ek__BackingField;
			}
		}

		private SprintInputDescription(string id)
			: base(null, 0)
		{
		}
	}
}
