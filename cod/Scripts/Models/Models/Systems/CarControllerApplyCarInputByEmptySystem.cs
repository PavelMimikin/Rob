using System;
using System.Runtime.CompilerServices;
using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.CarControlOwner;
using Models.Models.CarDriveInput;
using Models.Models.CarSteering;
using Models.Models.PrimitiveModel;
using Models.References.Car;

namespace Models.Systems
{
	[TupleElementNames(new string[] { "controlOwner", "handBrake", "carMoveInput", "driveInput", "steering", "horn" })]
	public class CarControllerApplyCarInputByEmptySystem : System<ValueTuple<CarControlOwnerModel, IPrimitiveModel<bool>, IPrimitiveModel<CarMoveInputDescription>, CarDriveInputModel, CarSteeringModel, IPrimitiveModel<bool>>>
	{
		protected override void Tick(ITick tick)
		{
		}

		public CarControllerApplyCarInputByEmptySystem()
			: base(0)
		{
		}
	}
}
