using System.Runtime.CompilerServices;
using Models.Models.FurnitureLootEntityInventory;

namespace Game.Battle.EntityModel.FurnitureLoot
{
	public class FurnitureLootInventoryEntityModel : EntityModel
	{
		[CompilerGenerated]
		private readonly FurnitureLootEntityInventoryModel _003CServerModel_003Ek__BackingField;

		public FurnitureLootEntityInventoryModel ServerModel
		{
			[CompilerGenerated]
			get
			{
				return _003CServerModel_003Ek__BackingField;
			}
		}

		public FurnitureLootInventoryEntityModel(int id, FurnitureLootEntityInventoryModel serverModel)
			: base(0)
		{
		}
	}
}
