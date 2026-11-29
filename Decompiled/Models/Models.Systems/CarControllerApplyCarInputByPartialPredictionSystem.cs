using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.CarBurnoutInput;
using Models.Models.CarDriveInput;
using Models.Models.CarHandBrakeInput;
using Models.Models.PhysicsScene;
using Models.Models.PrimitiveModel;
using Models.Models.TickDataModels.Car;
using Models.Models.TickDataModels.Vehicle;
using Models.Physics.PhysicsBodies;
using Models.References.Car;

namespace Models.Systems;

public class CarControllerApplyCarInputByPartialPredictionSystem : System<(PhysicsBodyId bodyId, CarDriveInputModel driveInput, IPrimitiveModel<CarMoveInputDescription> carMoveInput, CarDescription carDescription, VehicleTransformTickDataModel transformTickData, IPrimitiveModel<bool> handBrake, CarHandBrakeInputModel handBrakeInput, CarStateTickDataModel stateTickData, CarBurnoutInputModel burnoutInput)>
{
	private readonly PhysicsSceneModel _physicsSceneModel;

	public CarControllerApplyCarInputByPartialPredictionSystem(PhysicsSceneModel physicsSceneModel)
		: base(0)
	{
	}

	protected override void Tick(ITick tick)
	{
	}

	private void ApplyParkingInput(CarDriveInputModel driveInput, float linearVelocityAlongZ)
	{
	}

	private void ApplyDriverLastInput(CarDescription carDescription, CarDriveInputModel driveInput, IPrimitiveModel<CarMoveInputDescription> carMoveInput, CarHandBrakeInputModel handBrakeInput, IPrimitiveModel<bool> handBrake, CarBurnoutInputModel burnoutInput, float linearVelocityAlongZ)
	{
	}
}
