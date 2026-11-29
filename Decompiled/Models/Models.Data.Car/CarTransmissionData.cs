using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;

namespace Models.Data.Car;

public class CarTransmissionData : CompositeData
{
	public IPrimitiveData<int> Gear { get; }

	public IPrimitiveData<bool> GearShiftInProcess { get; }

	public IPrimitiveData<long> GearShiftOverTs { get; }
}
