using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;

namespace Models.Data;

public class SafeClosePanelData : CompositeData
{
	public IPrimitiveData<bool> IsInProcess { get; }
}
