using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Framework.Replication.EnumItem;

namespace Models.References.Door
{
	public class DoorStateDescription : EnumItem
	{
		private static readonly Enum<DoorStateDescription> _enum;

		[CompilerGenerated]
		private static readonly DoorStateDescription _003COpenedForward_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly DoorStateDescription _003COpenedBackward_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly DoorStateDescription _003CClosed_003Ek__BackingField;

		public static ReadOnlyEnum<DoorStateDescription> Enum
		{
			get
			{
				return null;
			}
		}

		public static DoorStateDescription OpenedForward
		{
			[CompilerGenerated]
			get
			{
				return _003COpenedForward_003Ek__BackingField;
			}
		}

		public static DoorStateDescription OpenedBackward
		{
			[CompilerGenerated]
			get
			{
				return _003COpenedBackward_003Ek__BackingField;
			}
		}

		public static DoorStateDescription Closed
		{
			[CompilerGenerated]
			get
			{
				return _003CClosed_003Ek__BackingField;
			}
		}

		private DoorStateDescription(string id)
			: base(null, 0)
		{
		}
	}
}
