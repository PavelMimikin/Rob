using System.Runtime.CompilerServices;
using Models.Models.LootEntityInventory;

namespace Game.Battle.EntityModel.Loot
{
	public class LootInventoryEntityModel : EntityModel
	{
		[CompilerGenerated]
		private readonly LootEntityInventoryModel _003CServerModel_003Ek__BackingField;

		public LootEntityInventoryModel ServerModel
		{
			[CompilerGenerated]
			get
			{
				return _003CServerModel_003Ek__BackingField;
			}
		}

		public LootInventoryEntityModel(int id, LootEntityInventoryModel serverModel)
			: base(0)
		{
		}
	}
}
