using System.Collections.Generic;
using System.Runtime.CompilerServices;
using References.Attributes;

namespace Models.References.Location.LocationPlotSpotsPresets
{
	[BinarySerializable]
	public class LocationPlotSpotsDescription
	{
		[CompilerGenerated]
		private readonly PlotSpotOrientedPoint[] _003CSpotsPoints_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IReadOnlyList<int[]> _003CSpotsPointsIndexesPresets_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IReadOnlyList<LocationPlotSpotsPreset> _003CPresets_003Ek__BackingField;

		public PlotSpotOrientedPoint[] SpotsPoints
		{
			[CompilerGenerated]
			get
			{
				return _003CSpotsPoints_003Ek__BackingField;
			}
		}

		public IReadOnlyList<int[]> SpotsPointsIndexesPresets
		{
			[CompilerGenerated]
			get
			{
				return _003CSpotsPointsIndexesPresets_003Ek__BackingField;
			}
		}

		public IReadOnlyList<LocationPlotSpotsPreset> Presets
		{
			[CompilerGenerated]
			get
			{
				return _003CPresets_003Ek__BackingField;
			}
		}

		public LocationPlotSpotsDescription(PlotSpotOrientedPoint[] spotsPoints, IReadOnlyList<int[]> spotsPointsIndexesPresets)
		{
		}
	}
}
