using Client.Models.LocationBuilderPlotSlotCollidersModel;
using Models.References;

namespace Client.Models.LocationBuilderPlotsCollidersModel
{
	public interface ILocationBuilderPlotsCollidersModel
	{
		ILocationBuilderPlotSlotCollidersModel GetPlotSlotColliders(PlotSlotDescription slot);
	}
}
