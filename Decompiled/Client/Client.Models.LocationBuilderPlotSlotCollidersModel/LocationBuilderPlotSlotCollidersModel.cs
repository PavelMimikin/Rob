using System.Collections.Generic;
using Models.References.Builder;
using Models.References.Plot;
using Models.Utils.Data.Colliders;

namespace Client.Models.LocationBuilderPlotSlotCollidersModel;

public class LocationBuilderPlotSlotCollidersModel : ILocationBuilderPlotSlotCollidersModel
{
	private readonly Dictionary<OutbuildingSlotDescription, CollidersIdData> _outbuildingColliders;

	public CollidersIdData MainBuilding { get; }

	public CollidersIdData CompoundWall { get; }

	public LocationBuilderPlotSlotCollidersModel(PlotSchemeDescription scheme)
	{
	}

	public CollidersIdData OutBuilding(OutbuildingSlotDescription slot)
	{
		return null;
	}
}
