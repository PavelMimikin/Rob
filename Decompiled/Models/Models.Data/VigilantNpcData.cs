using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Models.References.VigilantNpc;

namespace Models.Data;

public class VigilantNpcData : CompositeData
{
	public IPrimitiveData<VigilantNpcStateDescription> State { get; }

	public IPrimitiveData<int> Progress { get; }

	public IPrimitiveData<long> CallTs { get; }

	public IPrimitiveData<bool> CashWithdrawalEventToggle { get; }

	public VigilantNpcData(LocationVigilantNpcDescription vigilantNpcDescription)
	{
	}
}
