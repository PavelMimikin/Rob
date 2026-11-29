using Models.Data;
using Models.Models.CashWithdrawal;
using Models.Models.PositionModel;
using Models.Models.PrimitiveModel;
using Models.References.Container;

namespace Models.Models.Container;

public class ContainerModel
{
	public int Id { get; }

	public LocationContainerDescription Description { get; }

	public IPositionModel InteractPositionModel { get; }

	public IPositionModel PositionModel { get; }

	public IPrimitiveModel<UnlockStateDescription> UnlockState { get; }

	public IPrimitiveModel<bool> IsEmpty { get; }

	public IPrimitiveModel<long> DrillEndTs { get; }

	public CashWithdrawalEventModel CashWithdrawalEventToggle { get; }

	public NoReplicationPrimitiveModel<int> DrillInitiatorEntityId { get; }

	public bool HasDrill => false;

	public ContainerModel(int id, ContainerData data)
	{
	}

	public bool IsBeingDrilled(long now)
	{
		return false;
	}

	public void FinishDrill()
	{
	}

	public void RemoveDrill()
	{
	}

	public void StartDrill(long endTs, int initiatorEntityId)
	{
	}
}
