using Models.Models.CarSteeringSettingsOverride;
using Models.References.Car;
using Models.References.Utils;

namespace Models.Models.CarSteeringSettings;

public class CarSteeringSettingsModel
{
	private readonly CarSteeringDescription _steeringDescription;

	private readonly CarSteeringSettingsOverrideModel _overrideModel;

	public Curve MaxSteeringAngleBySignedLinearVelocityAlongZRatioCurve => null;

	public float MaxSteeringAngle => 0f;

	public Curve SteeringAngleChangeSpeedBySignedLinearVelocityAlongZRatioCurve => null;

	public float SteeringAngleChangeSpeed => 0f;

	public CarSteeringSettingsModel(CarSteeringDescription steeringDescription, CarSteeringSettingsOverrideModel overrideModel)
	{
	}
}
