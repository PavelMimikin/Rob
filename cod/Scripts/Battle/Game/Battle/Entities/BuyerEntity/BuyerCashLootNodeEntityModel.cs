using System.Runtime.CompilerServices;
using Game.Battle.EntityModel;
using Game.Battle.Markers;
using Models.Models.CashLootNode;

namespace Game.Battle.Entities.BuyerEntity
{
	public class BuyerCashLootNodeEntityModel : Game.Battle.EntityModel.EntityModel
	{
		[CompilerGenerated]
		private readonly CashLootNodeModel _003CServerModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TriggerFirstLookMarkerModel _003CTriggerFirstLookMarkerModel_003Ek__BackingField;

		public CashLootNodeModel ServerModel
		{
			[CompilerGenerated]
			get
			{
				return _003CServerModel_003Ek__BackingField;
			}
		}

		public TriggerFirstLookMarkerModel TriggerFirstLookMarkerModel
		{
			[CompilerGenerated]
			get
			{
				return _003CTriggerFirstLookMarkerModel_003Ek__BackingField;
			}
		}

		public bool ContainsUserCash { get; set; }

		public float LastSaleTs { get; set; }

		public BuyerCashLootNodeEntityModel(int id, CashLootNodeModel serverModel)
			: base(0)
		{
		}
	}
}
