using System.Runtime.CompilerServices;
using Game.Battle.Entities.Player.Models;
using Game.Battle.Inventory;
using Models.Models.StorageBoxInventory;

namespace Game.Battle.EntityModel.StorageBox.Models
{
	public class StorageBoxInventoryEntityModel : EntityModel
	{
		[CompilerGenerated]
		private readonly StorageBoxInventoryModel _003CServerModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly BusySlotsModel _003CBusySlotsModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ChangedSlotsInventoryModel _003CChangedSlotsInventoryModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InventoryShadowAreaModel _003CShadowAreaModel_003Ek__BackingField;

		public StorageBoxInventoryModel ServerModel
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

		public StorageBoxInventoryEntityModel(int id, StorageBoxInventoryModel model)
			: base(0)
		{
		}
	}
}
