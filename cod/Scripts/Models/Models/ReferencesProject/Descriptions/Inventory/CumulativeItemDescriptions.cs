using System;
using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Models.References.Inventory;
using Models.References.RobberAuthority;

namespace Models.ReferencesProject.Descriptions.Inventory
{
	public static class CumulativeItemDescriptions
	{
		private static readonly Enum<CumulativeItemDescription> _enum;

		[CompilerGenerated]
		private static readonly CumulativeItemDescription _003CDepositBoxKey_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly CumulativeItemDescription _003CUsbRubberDucky_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly CumulativeItemDescription _003CTablet_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly CumulativeItemDescription _003CCargoManifest1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly CumulativeItemDescription _003CCargoManifest2_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly CumulativeItemDescription _003CCargoManifest3_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly CumulativeItemDescription _003CActionCamera1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly CumulativeItemDescription _003CActionCamera2_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly CumulativeItemDescription _003CActionCamera3_003Ek__BackingField;

		public static ReadOnlyEnum<CumulativeItemDescription> Enum
		{
			get
			{
				return null;
			}
		}

		public static CumulativeItemDescription DepositBoxKey
		{
			[CompilerGenerated]
			get
			{
				return _003CDepositBoxKey_003Ek__BackingField;
			}
		}

		public static CumulativeItemDescription UsbRubberDucky
		{
			[CompilerGenerated]
			get
			{
				return _003CUsbRubberDucky_003Ek__BackingField;
			}
		}

		public static CumulativeItemDescription Tablet
		{
			[CompilerGenerated]
			get
			{
				return _003CTablet_003Ek__BackingField;
			}
		}

		public static CumulativeItemDescription CargoManifest1
		{
			[CompilerGenerated]
			get
			{
				return _003CCargoManifest1_003Ek__BackingField;
			}
		}

		public static CumulativeItemDescription CargoManifest2
		{
			[CompilerGenerated]
			get
			{
				return _003CCargoManifest2_003Ek__BackingField;
			}
		}

		public static CumulativeItemDescription CargoManifest3
		{
			[CompilerGenerated]
			get
			{
				return _003CCargoManifest3_003Ek__BackingField;
			}
		}

		public static CumulativeItemDescription ActionCamera1
		{
			[CompilerGenerated]
			get
			{
				return _003CActionCamera1_003Ek__BackingField;
			}
		}

		public static CumulativeItemDescription ActionCamera2
		{
			[CompilerGenerated]
			get
			{
				return _003CActionCamera2_003Ek__BackingField;
			}
		}

		public static CumulativeItemDescription ActionCamera3
		{
			[CompilerGenerated]
			get
			{
				return _003CActionCamera3_003Ek__BackingField;
			}
		}

		private static CumulativeItemDescription New(string id, CumulativeItemTypeDescription cumulativeItemType, int maxPointsAmount, Func<InventoryItemDescription> itemForConversion, RobberAuthorityLevelDescription requiredAuthorityLevel)
		{
			return null;
		}
	}
}
