using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Framework.Replication.EnumItem;

namespace Models.References
{
	public class LocationEventDescription : EnumItem
	{
		private static readonly Enum<LocationEventDescription> _enum;

		[CompilerGenerated]
		private readonly long _003CEventTime_003Ek__BackingField;

		[CompilerGenerated]
		private readonly long _003CPrepareTime_003Ek__BackingField;

		[CompilerGenerated]
		private readonly long _003CCargoInteractionTime_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly LocationEventDescription _003CCargoDelivery_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly LocationEventDescription _003CTakeCargo_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly LocationEventDescription _003CUnlockContainer_003Ek__BackingField;

		public static ReadOnlyEnum<LocationEventDescription> Enum
		{
			get
			{
				return null;
			}
		}

		public long EventTime
		{
			[CompilerGenerated]
			get
			{
				return _003CEventTime_003Ek__BackingField;
			}
		}

		public long PrepareTime
		{
			[CompilerGenerated]
			get
			{
				return _003CPrepareTime_003Ek__BackingField;
			}
		}

		public long CargoInteractionTime
		{
			[CompilerGenerated]
			get
			{
				return _003CCargoInteractionTime_003Ek__BackingField;
			}
		}

		public static LocationEventDescription CargoDelivery
		{
			[CompilerGenerated]
			get
			{
				return _003CCargoDelivery_003Ek__BackingField;
			}
		}

		public static LocationEventDescription TakeCargo
		{
			[CompilerGenerated]
			get
			{
				return _003CTakeCargo_003Ek__BackingField;
			}
		}

		public static LocationEventDescription UnlockContainer
		{
			[CompilerGenerated]
			get
			{
				return _003CUnlockContainer_003Ek__BackingField;
			}
		}

		private LocationEventDescription(string id, long eventTime, long prepareTime, long cargoInteractionTime)
			: base(null, 0)
		{
		}
	}
}
