using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.CarControlOwner;
using Models.Models.CarDriveInput;
using Models.Models.CarSteering;
using Models.Models.PhysicsScene;
using Models.Models.PrimitiveModel;
using Models.Models.TickDataModels.Vehicle;
using Models.Physics.PhysicsBodies;
using Models.References.Car;

namespace Models.Systems;

public class CarControllerApplyCarInputByParkingSystem : System<(PhysicsBodyId bodyId, CarDriveInputModel driveInput, IPrimitiveModel<CarMoveInputDescription> carMoveInput, CarControlOwnerModel controlOwner, IPrimitiveModel<bool> handBrake, CarSteeringModel steering, IPrimitiveModel<bool> horn, VehicleTransformTickDataModel transformTickData)>
{
	private readonly PhysicsSceneModel _physicsSceneModel;

	public CarControllerApplyCarInputByParkingSystem(PhysicsSceneModel physicsSceneModel)
		: base(0)
	{
	}

	protected override void Tick(ITick tick)
	{
	}
}
