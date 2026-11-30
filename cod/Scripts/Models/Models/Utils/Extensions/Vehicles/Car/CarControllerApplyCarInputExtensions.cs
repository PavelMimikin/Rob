using System;
using Models.Models.CarBurnoutInput;
using Models.Models.CarDriveInput;
using Models.Models.CarHandBrakeInput;
using Models.Models.CarSteeringInput;
using Models.References.Car;

namespace Models.Utils.Extensions.Vehicles.Car
{
	public static class CarControllerApplyCarInputExtensions
	{
		public static CarMoveInputDescription ConvertDriverInputToCarMoveInput(float zDriverInput, bool burnoutDriverInput, bool isEngineSpeedEnoughForHandling)
		{
			return null;
		}

		public static ValueTuple<bool, bool> ConvertDriverInputToCarSteeringInput(float xDriverInput, bool isForceSteering, bool isForceSteeringToLeft)
		{
			return default(ValueTuple<bool, bool>);
		}

		public static CarMoveInputDescription ConvertParkingInputToCarMoveInput(bool isBrakeForward, bool isBrakeBackward)
		{
			return null;
		}

		public static void SetCarInputByDriverInputFromData(CarMoveInputDescription carMoveInputValue, bool handBrakeDriverInput, CarDescription carDescription, float linearVelocityAlongZ, CarDriveInputModel driveInput, CarHandBrakeInputModel handBrakeInput, CarBurnoutInputModel burnoutInput)
		{
		}

		public static void ClearCarMoveInput(CarDriveInputModel driveInput, CarHandBrakeInputModel handBrakeInput, CarBurnoutInputModel burnoutInput)
		{
		}

		public static void ClearCarSteeringInput(CarSteeringInputModel steeringInput)
		{
		}
	}
}
