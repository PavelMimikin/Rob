using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;

namespace Models.Data;

public class CodexEntryData : CompositeData
{
	public IPrimitiveData<bool> IsStarted { get; }

	public IPrimitiveData<bool> IsFinished { get; }
}
