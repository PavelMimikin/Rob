using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Framework.Replication.EnumItem;

namespace Models.References.Inventory
{
	public class EquipSlotDelayDescription : EnumItem
	{
		public static readonly long NoDelayValue;

		private static readonly Enum<EquipSlotDelayDescription> _enum;

		[CompilerGenerated]
		private readonly long _003CDelayTime_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly EquipSlotDelayDescription _003CPrimaryWeapon_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly EquipSlotDelayDescription _003CSecondaryWeapon_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly EquipSlotDelayDescription _003CVest_003Ek__BackingField;

		public static ReadOnlyEnum<EquipSlotDelayDescription> Enum
		{
			get
			{
				return null;
			}
		}

		public long DelayTime
		{
			[CompilerGenerated]
			get
			{
				return _003CDelayTime_003Ek__BackingField;
			}
		}

		public static EquipSlotDelayDescription PrimaryWeapon
		{
			[CompilerGenerated]
			get
			{
				return _003CPrimaryWeapon_003Ek__BackingField;
			}
		}

		public static EquipSlotDelayDescription SecondaryWeapon
		{
			[CompilerGenerated]
			get
			{
				return _003CSecondaryWeapon_003Ek__BackingField;
			}
		}

		public static EquipSlotDelayDescription Vest
		{
			[CompilerGenerated]
			get
			{
				return _003CVest_003Ek__BackingField;
			}
		}

		private EquipSlotDelayDescription(string id, long delayTime)
			: base(null, 0)
		{
		}
	}
}
