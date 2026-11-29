using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;

namespace Models.Data.SettingsOverride.Vehicles;

public class VehicleEngineSettingsOverrideData : CompositeData
{
	public IPrimitiveData<bool> OverrideEnabled { get; }

	public IPrimitiveData<long> StartDuration { get; }

	public IPrimitiveData<long> StopDuration { get; }

	public IPrimitiveData<float> MinNormalizedSpeedForHandling { get; }
}
