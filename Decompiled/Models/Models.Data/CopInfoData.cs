using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;

namespace Models.Data;

public class CopInfoData : CompositeData
{
	public IPrimitiveData<int> ArrestedBagTrigger { get; }

	public IPrimitiveData<long> ChangeRoleCooldownEndTs { get; }
}
