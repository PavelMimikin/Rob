using Framework.Core.Now;
using Models.Models.CarDriveInput;
using Models.Models.PrimitiveModel;
using Models.Models.VehicleTransform;
using Models.Models.Velocity;
using Models.References.Car;

namespace Game.Battle.Entities.Car
{
	public class CarDriverLookAtRearviewMirrorModelUpdater : LODUpdater
	{
		private readonly CarDriveInputModel _driveInputModel;

		private readonly VehicleTransformModel _carTransformModel;

		private readonly VelocityModel _velocityModel;

		private readonly IPrimitiveModel<CarMoveInputDescription> _carInput;

		private readonly INow _now;

		public CarDriverLookAtRearviewMirrorModelUpdater(CarDriveInputModel driveInputModel, VehicleTransformModel carTransformModel, VelocityModel velocityModel, IPrimitiveModel<CarMoveInputDescription> carInput, INow now)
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
	}
}
