using Models.Data;
using Models.Models.PlotHelicopterDestroy;
using Models.Models.PlotHelicopterInitialize;
using Models.Models.PlotVehicleModel;
using Models.Models.PlotVehicleModelAdapter;
using Models.References;
using Models.References.Helicopter;

namespace Models.Models.PlotHelicopter;

public class PlotHelicopterModel : PlotVehicleModel<PlotHelicopterSlotDescription, HelicopterDescription>, IPlotVehicleModel<PlotHelicopterSlotDescription, HelicopterDescription>, IPlotVehicleModel
{
	public PlotHelicopterInitializeModel InitializeModel { get; }

	public PlotHelicopterDestroyModel DestroyModel { get; }

	public PlotHelicopterModel(PlotHelicopterData data)
		: base((PlotVehicleData<HelicopterDescription>)null, (IPlotVehicleModelAdapter<HelicopterDescription>)null)
	{
	}
}
