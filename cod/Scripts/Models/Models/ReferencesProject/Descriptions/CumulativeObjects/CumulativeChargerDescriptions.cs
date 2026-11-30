using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Models.References.CumulativeObjects;
using Models.References.Inventory;

namespace Models.ReferencesProject.Descriptions.CumulativeObjects
{
	public static class CumulativeChargerDescriptions
	{
		private static readonly Enum<CumulativeChargerDescription> _enum;

		[CompilerGenerated]
		private static readonly CumulativeChargerDescription _003CCumulativeChargerUsbRubberDucky0_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly CumulativeChargerDescription _003CCumulativeChargerUsbRubberDucky1_003Ek__BackingField;

		public static ReadOnlyEnum<CumulativeChargerDescription> Enum
		{
			get
			{
				return null;
			}
		}

		public static CumulativeChargerDescription CumulativeChargerUsbRubberDucky0
		{
			[CompilerGenerated]
			get
			{
				return _003CCumulativeChargerUsbRubberDucky0_003Ek__BackingField;
			}
		}

		public static CumulativeChargerDescription CumulativeChargerUsbRubberDucky1
		{
			[CompilerGenerated]
			get
			{
				return _003CCumulativeChargerUsbRubberDucky1_003Ek__BackingField;
			}
		}

		private static CumulativeChargerDescription New(string id, int cumulativePoints, CumulativeItemDescription targetCumulativeItem)
		{
			return null;
		}
	}
}
