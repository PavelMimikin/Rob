using System.Runtime.CompilerServices;
using Game.Battle.EntityModel;
using Models.Models.BuyerEntityInventory;

namespace Game.Battle.Entities.BuyerEntity
{
	public class BuyerInventoryEntityModel : Game.Battle.EntityModel.EntityModel
	{
		[CompilerGenerated]
		private readonly BuyerEntityInventoryModel _003CServerModel_003Ek__BackingField;

		public BuyerEntityInventoryModel ServerModel
		{
			[CompilerGenerated]
			get
			{
				return _003CServerModel_003Ek__BackingField;
			}
		}

		public BuyerInventoryEntityModel(int id, BuyerEntityInventoryModel serverModel)
			: base(0)
		{
		}
	}
}
