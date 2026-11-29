using System.Collections.Generic;
using References.Attributes;

namespace Models.References.Location.LocationPlotSpotsPresets;

[BinarySerializable]
public class LocationPlotSpotsDescription
{
	public PlotSpotOrientedPoint[] SpotsPoints { get; }

	public IReadOnlyList<int[]> SpotsPointsIndexesPresets { get; }

	public IReadOnlyList<LocationPlotSpotsPreset> Presets { get; }

	public LocationPlotSpotsDescription(PlotSpotOrientedPoint[] spotsPoints, IReadOnlyList<int[]> spotsPointsIndexesPresets)
	{
	}
}
