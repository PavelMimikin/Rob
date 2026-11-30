using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Models.References.CashLootNode;

namespace Models.Data
{
	public class CashLootNodeData : CompositeData
	{
		[CompilerGenerated]
		private readonly LocationCashLootNodeDescription _003CDescription_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CCashAmount_003Ek__BackingField;

		public LocationCashLootNodeDescription Description
		{
			[CompilerGenerated]
			get
			{
				return _003CDescription_003Ek__BackingField;
			}
		}

		public IPrimitiveData<int> CashAmount
		{
			[CompilerGenerated]
			get
			{
				return _003CCashAmount_003Ek__BackingField;
			}
		}

		public CashLootNodeData(LocationCashLootNodeDescription description)
		{
		}
	}
}
