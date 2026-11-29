using Framework.Replication.Data.Primitive;
using Models.Data;
using Models.References.CashLootNode;

namespace Models.Models.CashLootNode;

public class CashLootNodeModel
{
	private readonly IPrimitiveData<int> _cashAmountData;

	public LocationCashLootNodeDescription Description { get; }

	public int CashAmount => 0;

	public CashLootNodeModel(CashLootNodeData data)
	{
	}

	public void TakeCash(int amount)
	{
	}

	public void PutCash(int addAmount)
	{
	}

	public bool CheckArrest()
	{
		return false;
	}

	public void Arrest()
	{
	}
}
