using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Framework.Replication.EnumItem;

namespace Models.References.Water.Plot
{
	public class OutbuildingPlotWaterZoneSlotDescription : EnumItem
	{
		private static readonly Enum<OutbuildingPlotWaterZoneSlotDescription> _enum;

		[CompilerGenerated]
		private static readonly OutbuildingPlotWaterZoneSlotDescription _003CSlot0_003Ek__BackingField;

		public static ReadOnlyEnum<OutbuildingPlotWaterZoneSlotDescription> Enum
		{
			get
			{
				return null;
			}
		}

		public static OutbuildingPlotWaterZoneSlotDescription Slot0
		{
			[CompilerGenerated]
			get
			{
				return _003CSlot0_003Ek__BackingField;
			}
		}

		private OutbuildingPlotWaterZoneSlotDescription(string id)
			: base(null, 0)
		{
		}
	}
}
