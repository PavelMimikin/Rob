using System.Runtime.CompilerServices;
using Framework.Replication.Data.Primitive;
using Models.Data;
using Models.References.CashLootNode;

namespace Models.Models.CashLootNode
{
	public class CashLootNodeModel
	{
		private readonly IPrimitiveData<int> _cashAmountData;

		[CompilerGenerated]
		private readonly LocationCashLootNodeDescription _003CDescription_003Ek__BackingField;

		public LocationCashLootNodeDescription Description
		{
			[CompilerGenerated]
			get
			{
				return _003CDescription_003Ek__BackingField;
			}
		}

		public int CashAmount
		{
			get
			{
				return 0;
			}
		}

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
}
