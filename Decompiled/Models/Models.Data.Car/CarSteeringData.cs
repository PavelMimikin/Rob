using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;

namespace Models.Data.Car;

public class CarSteeringData : CompositeData
{
	public IPrimitiveData<float> Angle { get; }

	public IPrimitiveData<bool> ForceSteeringToLeft { get; }

	public IPrimitiveData<long> ForceSteeringEndTs { get; }
}
