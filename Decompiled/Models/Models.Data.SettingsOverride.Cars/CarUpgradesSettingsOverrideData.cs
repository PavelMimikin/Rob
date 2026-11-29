using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;

namespace Models.Data.SettingsOverride.Cars;

public class CarUpgradesSettingsOverrideData : CompositeData
{
	public IPrimitiveData<int> DataVersion { get; }

	public IPrimitiveData<byte[]> Ecu { get; }

	public IPrimitiveData<byte[]> EngineCooling { get; }

	public IPrimitiveData<byte[]> SteeringRack { get; }

	public IPrimitiveData<byte[]> Suspension { get; }

	public IPrimitiveData<byte[]> Turbocharger { get; }
}
