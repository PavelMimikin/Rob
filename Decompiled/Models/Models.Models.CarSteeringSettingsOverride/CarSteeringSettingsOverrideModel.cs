using Models.Data.SettingsOverride.Cars;
using Models.References.Utils;

namespace Models.Models.CarSteeringSettingsOverride;

public class CarSteeringSettingsOverrideModel
{
	private readonly CarSteeringSettingsOverrideData _data;

	private int _dataVersion;

	private Curve _maxSteeringAngleBySignedLinearVelocityAlongZRatioCurve;

	private Curve _steeringAngleChangeSpeedBySignedLinearVelocityAlongZRatioCurve;

	public bool OverrideEnabled => false;

	public Curve MaxSteeringAngleBySignedLinearVelocityAlongZRatioCurve => null;

	public float MaxSteeringAngle => 0f;

	public Curve SteeringAngleChangeSpeedBySignedLinearVelocityAlongZRatioCurve => null;

	public float SteeringAngleChangeSpeed => 0f;

	public CarSteeringSettingsOverrideModel(CarSteeringSettingsOverrideData data)
	{
	}

	public void SetOverrideData(byte[] maxSteeringAngleBySignedLinearVelocityAlongZRatioCurve, float maxSteeringAngle, byte[] steeringAngleChangeSpeedBySignedLinearVelocityAlongZRatioCurve, float steeringAngleChangeSpeed)
	{
	}

	private void AlignLocalVersionWithDataVersion()
	{
	}
}
