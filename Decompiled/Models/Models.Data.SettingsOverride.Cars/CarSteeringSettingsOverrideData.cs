using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;

namespace Models.Data.SettingsOverride.Cars;

public class CarSteeringSettingsOverrideData : CompositeData
{
	public IPrimitiveData<int> DataVersion { get; }

	public IPrimitiveData<byte[]> MaxSteeringAngleBySignedLinearVelocityAlongZRatioCurve { get; }

	public IPrimitiveData<float> MaxSteeringAngle { get; }

	public IPrimitiveData<byte[]> SteeringAngleChangeSpeedBySignedLinearVelocityAlongZRatioCurve { get; }

	public IPrimitiveData<float> SteeringAngleChangeSpeed { get; }
}
