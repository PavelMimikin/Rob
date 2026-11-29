using Models.Models.CarBurnoutSettingsOverride;
using Models.References.Car;

namespace Models.Models.CarBurnoutSettings;

public class CarBurnoutSettingsModel
{
	private readonly CarBurnoutDescription _burnoutDescription;

	private readonly CarBurnoutSettingsOverrideModel _overrideModel;

	public float BurnoutStartMaxLinearVelocity => 0f;

	public float BurnoutStartMaxAngularVelocity => 0f;

	public float BurnoutMaxLinearVelocity => 0f;

	public float BurnoutMaxAngularVelocity => 0f;

	public float BurnoutStartMaxLinearVelocitySqr => 0f;

	public float BurnoutStartMaxAngularVelocitySqr => 0f;

	public float BurnoutMaxLinearVelocitySqr => 0f;

	public float BurnoutMaxAngularVelocitySqr => 0f;

	public float TorqueAcceleration => 0f;

	public float RotationAxisPairFrictionStiffness => 0f;

	public float OuterFrictionStiffness => 0f;

	public CarBurnoutSettingsModel(CarBurnoutDescription burnoutDescription, CarBurnoutSettingsOverrideModel overrideModel)
	{
	}
}
