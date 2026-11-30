using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Framework.Replication.EnumItem;

namespace Models.References.Input
{
	public class CrouchInputDescription : EnumItem
	{
		private static readonly Enum<CrouchInputDescription> _enum;

		[CompilerGenerated]
		private static readonly CrouchInputDescription _003CEnable_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly CrouchInputDescription _003CDisable_003Ek__BackingField;

		public static ReadOnlyEnum<CrouchInputDescription> Enum
		{
			get
			{
				return null;
			}
		}

		public static CrouchInputDescription Enable
		{
			[CompilerGenerated]
			get
			{
				return _003CEnable_003Ek__BackingField;
			}
		}

		public static CrouchInputDescription Disable
		{
			[CompilerGenerated]
			get
			{
				return _003CDisable_003Ek__BackingField;
			}
		}

		private CrouchInputDescription(string id)
			: base(null, 0)
		{
		}
	}
}
