using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;

namespace Models.Data.SettingsOverride.Cars;

public class CarTransmissionSettingsOverrideData : CompositeData
{
	public IPrimitiveData<int> DataVersion { get; }

	public IPrimitiveData<byte[]> ForwardGears { get; }

	public IPrimitiveData<float> DriveForceAcceleration { get; }

	public IPrimitiveData<float> ReverseDriveForceAcceleration { get; }

	public IPrimitiveData<float> BrakeForceAcceleration { get; }

	public IPrimitiveData<long> GearShiftDuration { get; }

	public IPrimitiveData<long> GearShiftCooldown { get; }
}
