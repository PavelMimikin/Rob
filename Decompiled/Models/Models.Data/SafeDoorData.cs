using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;

namespace Models.Data;

public class SafeDoorData : CompositeData
{
	public IPrimitiveData<bool> IsUnlocked { get; }

	public IPrimitiveData<long> UnlockEndTs { get; }

	public IPrimitiveData<bool> IsWaitingForTransition { get; }
}
