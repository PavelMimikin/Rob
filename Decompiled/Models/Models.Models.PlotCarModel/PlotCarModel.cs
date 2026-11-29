using Models.Data;
using Models.Models.CarUpgradesSlots;
using Models.Models.PlotCarDestroy;
using Models.Models.PlotCarInitialize;
using Models.Models.PlotVehicleModel;
using Models.Models.PlotVehicleModelAdapter;
using Models.Models.PrimitiveModel;
using Models.References;
using Models.References.Car;

namespace Models.Models.PlotCarModel;

public class PlotCarModel : PlotVehicleModel<PlotCarSlotDescription, CarDescription>, IPlotCarModel, IPlotVehicleModel<PlotCarSlotDescription, CarDescription>, IPlotVehicleModel
{
	public PlotCarInitializeModel InitializeModel { get; }

	public PlotCarDestroyModel DestroyModel { get; }

	public IPrimitiveModel<bool> IsHoodOpened { get; }

	public CarUpgradesSlotsModel UpgradesSlots { get; }

	public PlotCarModel(PlotCarData data)
		: base((PlotVehicleData<CarDescription>)null, (IPlotVehicleModelAdapter<CarDescription>)null)
	{
	}
}
