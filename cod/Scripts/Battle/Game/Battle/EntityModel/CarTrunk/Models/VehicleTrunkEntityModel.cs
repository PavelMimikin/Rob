using System.Runtime.CompilerServices;
using Game.Battle.Entities.Player.Models;
using Game.Battle.Inventory;
using Models.Models.VehicleTrunk;
using Models.Models.VehicleTrunkInventories;

namespace Game.Battle.EntityModel.CarTrunk.Models
{
	public class VehicleTrunkEntityModel : EntityModel
	{
		[CompilerGenerated]
		private readonly VehicleTrunkModel _003CServerModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly BusySlotsModel _003CBusySlotsModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ChangedSlotsInventoryModel _003CChangedSlotsInventoryModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InventoryShadowAreaModel _003CShadowAreaModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly VehicleTrunkInventoriesModel _003CInventoriesModel_003Ek__BackingField;

		public VehicleTrunkModel ServerModel
		{
			[CompilerGenerated]
			get
			{
				return _003CServerModel_003Ek__BackingField;
			}
		}

		public BusySlotsModel BusySlotsModel
		{
			[CompilerGenerated]
			get
			{
				return _003CBusySlotsModel_003Ek__BackingField;
			}
		}

		public ChangedSlotsInventoryModel ChangedSlotsInventoryModel
		{
			[CompilerGenerated]
			get
			{
				return _003CChangedSlotsInventoryModel_003Ek__BackingField;
			}
		}

		public InventoryShadowAreaModel ShadowAreaModel
		{
			[CompilerGenerated]
			get
			{
				return _003CShadowAreaModel_003Ek__BackingField;
			}
		}

		public VehicleTrunkInventoriesModel InventoriesModel
		{
			[CompilerGenerated]
			get
			{
				return _003CInventoriesModel_003Ek__BackingField;
			}
		}

		public VehicleTrunkEntityModel(int id, VehicleTrunkModel model)
			: base(0)
		{
		}
	}
}
