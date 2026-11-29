using System.Collections.Generic;
using Models.References.Location.LocationPlotSpotsPresets;

namespace Models.References.Location;

public class LocationPlotSpotsPreset
{
	public IReadOnlyList<PlotSpotOrientedPoint> Spots { get; }

	public LocationPlotSpotsPreset(IReadOnlyList<PlotSpotOrientedPoint> spots)
	{
	}
}
