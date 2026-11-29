using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;

namespace Models.Data.Helicopter;

public class HelicopterWheelData : CompositeData
{
	public IPrimitiveData<int> SpringLength { get; }
}
