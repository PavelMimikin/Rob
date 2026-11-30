using System.Runtime.CompilerServices;
using Models.References.Location.LocationPlotSpotsPresets;

namespace Models.ReferencesProject.Descriptions.Location.SettlementLocationsPlotSpotsPreset
{
	public class SettlementLocationsPlotSpotsPreset
	{
		[CompilerGenerated]
		private readonly LocationPlotSpotsDescription _003CSettlementPlotSpots_003Ek__BackingField;

		[CompilerGenerated]
		private readonly LocationPlotSpotsDescription _003CSettlement2PlotSpots_003Ek__BackingField;

		public LocationPlotSpotsDescription SettlementPlotSpots
		{
			[CompilerGenerated]
			get
			{
				return _003CSettlementPlotSpots_003Ek__BackingField;
			}
		}

		public LocationPlotSpotsDescription Settlement2PlotSpots
		{
			[CompilerGenerated]
			get
			{
				return _003CSettlement2PlotSpots_003Ek__BackingField;
			}
		}

		public SettlementLocationsPlotSpotsPreset(LocationPlotSpotsDescription settlementPlotSpots, LocationPlotSpotsDescription settlement2PlotSpots)
		{
		}
	}
}
