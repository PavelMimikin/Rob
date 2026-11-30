using Client.Models.LocationBuilderPlotSlotDamageZonesModel;
using Models.References;

namespace Client.Models.LocationBuilderPlotsDamageZonesModel
{
	public interface ILocationBuilderPlotsDamageZonesModel
	{
		ILocationBuilderPlotSlotDamageZonesModel GetPlotSlotDamageZones(PlotSlotDescription slot);
	}
}
