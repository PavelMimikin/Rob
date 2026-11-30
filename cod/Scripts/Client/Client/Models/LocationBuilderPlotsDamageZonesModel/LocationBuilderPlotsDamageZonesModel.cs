using System.Collections.Generic;
using Client.Models.LocationBuilderPlotSlotDamageZonesModel;
using Models.References;

namespace Client.Models.LocationBuilderPlotsDamageZonesModel
{
	public class LocationBuilderPlotsDamageZonesModel : ILocationBuilderPlotsDamageZonesModel
	{
		private readonly Dictionary<PlotSlotDescription, ILocationBuilderPlotSlotDamageZonesModel> _slotDamageZones;

		public LocationBuilderPlotsDamageZonesModel(IEnumerable<PlotSlotDescription> slots)
		{
		}

		public ILocationBuilderPlotSlotDamageZonesModel GetPlotSlotDamageZones(PlotSlotDescription slot)
		{
			return null;
		}
	}
}
