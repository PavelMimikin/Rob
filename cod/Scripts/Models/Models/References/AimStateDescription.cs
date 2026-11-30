using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Framework.Replication.EnumItem;

namespace Models.References
{
	public class AimStateDescription : EnumItem
	{
		private static readonly Enum<AimStateDescription> _enum;

		[CompilerGenerated]
		private static readonly AimStateDescription _003CEntering_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly AimStateDescription _003CExiting_003Ek__BackingField;

		public static ReadOnlyEnum<AimStateDescription> Enum
		{
			get
			{
				return null;
			}
		}

		public static AimStateDescription Entering
		{
			[CompilerGenerated]
			get
			{
				return _003CEntering_003Ek__BackingField;
			}
		}

		public static AimStateDescription Exiting
		{
			[CompilerGenerated]
			get
			{
				return _003CExiting_003Ek__BackingField;
			}
		}

		private AimStateDescription(string id)
			: base(null, 0)
		{
		}
	}
}
