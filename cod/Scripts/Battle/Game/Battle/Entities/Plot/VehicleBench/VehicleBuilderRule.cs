using Game.Battle.EntityModel.VehicleBench;
using Models.Models.Plot;

namespace Game.Battle.Entities.Plot.VehicleBench
{
	public static class VehicleBuilderRule
	{
		public static VehicleBenchDialogView.VehicleItemType GetSlotState(IVehicleBenchSlotModel slotModel, BattleModel battleModel, PlotModel plotModel)
		{
			return VehicleBenchDialogView.VehicleItemType.Unavailable;
		}
	}
}
