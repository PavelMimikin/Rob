using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Models.References.Location.LocationPlotSpotsPresets;

namespace Models.References.Location
{
	public class LocationPlotSpotsPreset
	{
		[CompilerGenerated]
		private readonly IReadOnlyList<PlotSpotOrientedPoint> _003CSpots_003Ek__BackingField;

		public IReadOnlyList<PlotSpotOrientedPoint> Spots
		{
			[CompilerGenerated]
			get
			{
				return _003CSpots_003Ek__BackingField;
			}
		}

		public LocationPlotSpotsPreset(IReadOnlyList<PlotSpotOrientedPoint> spots)
		{
		}
	}
}
