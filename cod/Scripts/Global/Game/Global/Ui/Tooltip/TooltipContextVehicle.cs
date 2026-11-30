using System.Runtime.CompilerServices;
using Game.Global.Car;

namespace Game.Global.UI.Tooltip
{
	[IsReadOnly]
	public struct TooltipContextVehicle
	{
		public readonly VehicleCharacteristicTooltipData Characteristics;

		public readonly float Speed;

		public readonly float Handling;

		public readonly float Acceleration;

		public readonly bool IsWheelDriveActive;

		public readonly WheelDrive WheelDrive;

		public TooltipContextVehicle(VehicleCharacteristicTooltipData characteristics, float speed, float handling, float acceleration, bool isWheelDriveActive, WheelDrive wheelDrive)
		{
			Characteristics = null;
			Speed = 0f;
			Handling = 0f;
			Acceleration = 0f;
			IsWheelDriveActive = false;
			WheelDrive = WheelDrive.Front;
		}
	}
}
