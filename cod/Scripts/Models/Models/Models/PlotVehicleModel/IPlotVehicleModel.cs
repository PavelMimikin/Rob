using Models.Models.BreachStateEntity;
using Models.Models.DescriptionModel;
using Models.Models.InteractableObjectOpened;
using Models.Models.PlotVehicleSlotCollidersModel;
using Models.Models.PlotVehicleTransformModel;
using Models.Models.PrimitiveModel;
using Models.References.Plot;

namespace Models.Models.PlotVehicleModel
{
	public interface IPlotVehicleModel
	{
		int Id { get; }

		bool HasVehicle { get; }

		bool HasTrunk { get; }

		bool IsVehicleSpawned { get; set; }

		bool HasColliders { get; }

		IPlotVehicleTransformModel TransformModel { get; }

		IPlotVehicleSlotCollidersModel CollidersModel { get; }

		InteractableObjectOpenedModel TrunkOpenedModel { get; }

		IPrimitiveModel<bool> IsTrunkEmpty { get; }

		IPrimitiveModel<bool> HasFreeCargoSlot { get; }

		IPrimitiveModel<bool> HasCargo { get; }

		BreachStateEntityModel TrunkBreachModel { get; }

		void Clear();
	}
	public interface IPlotVehicleModel<TPlotVehicleSlotDescription, TVehicleDescription> : IPlotVehicleModel
	{
		DescriptionModel<LocationVehicleSlotDescription<TPlotVehicleSlotDescription>> DescriptionModel { get; }

		LocationVehicleSlotDescription<TPlotVehicleSlotDescription> Description { get; }

		TVehicleDescription VehicleDescription { get; }

		void SetVehicle(TVehicleDescription vehicleDescription);
	}
}
