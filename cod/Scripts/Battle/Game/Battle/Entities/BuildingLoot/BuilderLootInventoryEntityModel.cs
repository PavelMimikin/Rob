using System.Runtime.CompilerServices;
using Game.Battle.EntityModel;
using Models.Models.BuildingLootEntityInventory;

namespace Game.Battle.Entities.BuildingLoot
{
	public class BuilderLootInventoryEntityModel : Game.Battle.EntityModel.EntityModel
	{
		[CompilerGenerated]
		private readonly BuilderLootEntityInventoryModel _003CServerModel_003Ek__BackingField;

		public BuilderLootEntityInventoryModel ServerModel
		{
			[CompilerGenerated]
			get
			{
				return _003CServerModel_003Ek__BackingField;
			}
		}

		public BuilderLootInventoryEntityModel(int id, BuilderLootEntityInventoryModel serverModel)
			: base(0)
		{
		}
	}
}
