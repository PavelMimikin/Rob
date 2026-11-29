using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;

namespace Models.Data;

public class HitData : CompositeData
{
	public IPrimitiveData<int> Damage { get; }

	public IPrimitiveData<bool> IsHead { get; }

	public IPrimitiveData<bool> IsArmor { get; }

	public IPrimitiveData<bool> IsGrenade { get; }
}
