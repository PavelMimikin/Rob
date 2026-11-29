using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;

namespace Models.Data.SettingsOverride.Cars;

public class CarBurnoutSettingsOverrideData : CompositeData
{
	public IPrimitiveData<bool> OverrideEnabled { get; }

	public IPrimitiveData<float> BurnoutStartMaxLinearVelocity { get; }

	public IPrimitiveData<float> BurnoutStartMaxAngularVelocity { get; }

	public IPrimitiveData<float> BurnoutMaxLinearVelocity { get; }

	public IPrimitiveData<float> BurnoutMaxAngularVelocity { get; }

	public IPrimitiveData<float> TorqueAcceleration { get; }

	public IPrimitiveData<float> RotationAxisPairFrictionStiffness { get; }

	public IPrimitiveData<float> OuterFrictionStiffness { get; }
}
