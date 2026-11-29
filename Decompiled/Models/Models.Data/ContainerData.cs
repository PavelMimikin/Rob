using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Models.References.Container;

namespace Models.Data;

public class ContainerData : CompositeData
{
	public LocationContainerDescription Description { get; }

	public IPrimitiveData<UnlockStateDescription> UnlockState { get; }

	public IPrimitiveData<bool> IsEmpty { get; }

	public IPrimitiveData<long> DrillEndTs { get; }

	public IPrimitiveData<bool> CashWithdrawalEventToggle { get; }

	public ContainerData(LocationContainerDescription description)
	{
	}
}
