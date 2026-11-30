using System.Collections.Generic;
using Client.Models.LocationBuilderPlotSlotCollidersModel;
using Models.References;
using Models.References.Plot;

namespace Client.Models.LocationBuilderPlotsCollidersModel
{
	public class LocationBuilderPlotsCollidersModel : ILocationBuilderPlotsCollidersModel
	{
		private readonly Dictionary<PlotSlotDescription, ILocationBuilderPlotSlotCollidersModel> _slotColliders;

		public LocationBuilderPlotsCollidersModel(PlotSchemeDescription scheme, IEnumerable<PlotSlotDescription> slots)
		{
		}

		public ILocationBuilderPlotSlotCollidersModel GetPlotSlotColliders(PlotSlotDescription slot)
		{
			return null;
		}
	}
}
