using Game.Battle.Car;
using Models.Models.Car;
using Models.References.Vehicle;

namespace Game.Battle.EntityModel.Car.Wheel
{
	public class CarWheelTransformEntityModelUpdater : LODUpdater
	{
		private readonly CarClientModel _clientModel;

		private readonly CarModel _model;

		private readonly CarViewDescription _viewDescription;

		public CarWheelTransformEntityModelUpdater(CarClientModel clientModel, CarModel model, CarViewDescription viewDescription)
		{
		}

		protected override void InnerUpdate()
		{
		}

		protected override void InnerStart()
		{
		}

		protected override void InnerStop()
		{
		}

		private void UpdateAxleTransform(VehicleWheelDescription leftWheelDescription, VehicleWheelDescription rightWheelDescription, CarAxleClientModel axleClientModel, float suspensionVerticalOffset)
		{
		}

		private void UpdateWheelsPosition(VehicleWheelDescription leftWheelDescription, VehicleWheelDescription rightWheelDescription, CarAxleClientModel axleClientModel, float suspensionVerticalOffset)
		{
		}
	}
}
