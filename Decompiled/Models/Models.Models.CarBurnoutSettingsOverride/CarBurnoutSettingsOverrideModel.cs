using Models.Data.SettingsOverride.Cars;

namespace Models.Models.CarBurnoutSettingsOverride;

public class CarBurnoutSettingsOverrideModel
{
	private readonly CarBurnoutSettingsOverrideData _data;

	public bool OverrideEnabled => false;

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

	public CarBurnoutSettingsOverrideModel(CarBurnoutSettingsOverrideData data)
	{
	}

	public void SetOverrideData(float burnoutStartMaxLinearVelocity, float burnoutStartMaxAngularVelocity, float burnoutMaxLinearVelocity, float burnoutMaxAngularVelocity, float torqueAcceleration, float rotationAxisPairFrictionStiffness, float outerFrictionStiffness)
	{
	}
}
