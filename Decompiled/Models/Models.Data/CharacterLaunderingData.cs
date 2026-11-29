using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;

namespace Models.Data;

public class CharacterLaunderingData : CompositeData
{
	public IPrimitiveData<int> DirtyAmount { get; }

	public IPrimitiveData<int> CleanAmount { get; }

	public IPrimitiveData<long> LastTickTs { get; }
}
