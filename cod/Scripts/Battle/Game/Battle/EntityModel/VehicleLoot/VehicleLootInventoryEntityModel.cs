using System.Runtime.CompilerServices;
using Models.Models.VehicleLootEntityInventory;

namespace Game.Battle.EntityModel.VehicleLoot
{
	public class VehicleLootInventoryEntityModel : EntityModel
	{
		[CompilerGenerated]
		private readonly VehicleLootEntityInventoryModel _003CServerModel_003Ek__BackingField;

		public VehicleLootEntityInventoryModel ServerModel
		{
			[CompilerGenerated]
			get
			{
				return _003CServerModel_003Ek__BackingField;
			}
		}

		public VehicleLootInventoryEntityModel(int id, VehicleLootEntityInventoryModel serverModel)
			: base(0)
		{
		}
	}
}
