using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Framework.Replication.EnumItem;

namespace Models.References.Radio
{
	public class RadioStationDescription : EnumItem
	{
		private static readonly Enum<RadioStationDescription> _enum;

		[CompilerGenerated]
		private static readonly RadioStationDescription _003CStation0_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly RadioStationDescription _003CStation1_003Ek__BackingField;

		public static ReadOnlyEnum<RadioStationDescription> Enum
		{
			get
			{
				return null;
			}
		}

		public static RadioStationDescription Station0
		{
			[CompilerGenerated]
			get
			{
				return _003CStation0_003Ek__BackingField;
			}
		}

		public static RadioStationDescription Station1
		{
			[CompilerGenerated]
			get
			{
				return _003CStation1_003Ek__BackingField;
			}
		}

		private RadioStationDescription(string id)
			: base(null, 0)
		{
		}
	}
}
