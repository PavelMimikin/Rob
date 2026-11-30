using System.Collections.Generic;
using Models.Models.DamageZone;

namespace Client.Models.LocationBuilderPlotSlotDamageZonesModel
{
	public interface ILocationBuilderPlotSlotDamageZonesModel
	{
		IReadOnlyList<DamageZoneModel> CompoundWall { get; }
	}
}
