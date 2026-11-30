using Models.Models.CarUpgradesSlots;
using Models.Models.PlotCarDestroy;
using Models.Models.PlotCarInitialize;
using Models.Models.PlotVehicleModel;
using Models.Models.PrimitiveModel;
using Models.References;
using Models.References.Car;

namespace Models.Models.PlotCarModel
{
	public interface IPlotCarModel : IPlotVehicleModel<PlotCarSlotDescription, CarDescription>, IPlotVehicleModel
	{
		PlotCarInitializeModel InitializeModel { get; }

		PlotCarDestroyModel DestroyModel { get; }

		IPrimitiveModel<bool> IsHoodOpened { get; }

		CarUpgradesSlotsModel UpgradesSlots { get; }
	}
}
