using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;

namespace Models.Data.SettingsOverride.Helicopters;

public class HelicopterChassisSettingsOverrideData : CompositeData
{
	public IPrimitiveData<bool> OverrideEnabled { get; }

	public IPrimitiveData<float> FrictionAcceleration { get; }
}
