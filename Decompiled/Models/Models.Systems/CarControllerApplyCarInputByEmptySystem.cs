using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.CarControlOwner;
using Models.Models.CarDriveInput;
using Models.Models.CarSteering;
using Models.Models.PrimitiveModel;
using Models.References.Car;

namespace Models.Systems;

public class CarControllerApplyCarInputByEmptySystem : System<(CarControlOwnerModel controlOwner, IPrimitiveModel<bool> handBrake, IPrimitiveModel<CarMoveInputDescription> carMoveInput, CarDriveInputModel driveInput, CarSteeringModel steering, IPrimitiveModel<bool> horn)>
{
	protected override void Tick(ITick tick)
	{
	}

	public CarControllerApplyCarInputByEmptySystem()
		: base(0)
	{
	}
}
