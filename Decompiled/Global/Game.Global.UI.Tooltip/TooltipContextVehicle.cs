using Game.Global.Car;

namespace Game.Global.UI.Tooltip;

public readonly struct TooltipContextVehicle(VehicleCharacteristicTooltipData characteristics, float speed, float handling, float acceleration, bool isWheelDriveActive, WheelDrive wheelDrive)
{
	public readonly VehicleCharacteristicTooltipData Characteristics = null;

	public readonly float Speed = 0f;

	public readonly float Handling = 0f;

	public readonly float Acceleration = 0f;

	public readonly bool IsWheelDriveActive = false;

	public readonly WheelDrive WheelDrive = WheelDrive.Front;
}
