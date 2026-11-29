using System.Collections.Generic;
using Models.Models.DamageZone;

namespace Client.Models.LocationBuilderPlotSlotDamageZonesModel;

public class LocationBuilderPlotSlotDamageZonesModel : ILocationBuilderPlotSlotDamageZonesModel
{
	public IReadOnlyList<DamageZoneModel> CompoundWall { get; }
}
