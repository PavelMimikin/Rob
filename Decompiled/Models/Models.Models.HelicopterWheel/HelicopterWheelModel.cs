using System.Numerics;
using Models.Data.Helicopter;
using Models.Models.TickDataModels.Helicopter.Wheel;
using Models.Models.VehicleSuspensionSettings;
using Models.Models.VehicleWheelSpring;
using Models.References.Vehicle;

namespace Models.Models.HelicopterWheel;

public class HelicopterWheelModel
{
	private readonly VehicleWheelDescription _description;

	public bool IsForward => false;

	public bool IsLeft => false;

	public Vector3 LinkLocalOffsetFromCenterOfMass => default;

	public VehicleWheelSpringModel SpringLength { get; }

	public HelicopterWheelTickDataModel TickData { get; }

	public HelicopterWheelModel(HelicopterWheelData data, VehicleWheelDescription description, VehicleSuspensionSettingsModel settings)
	{
	}
}
