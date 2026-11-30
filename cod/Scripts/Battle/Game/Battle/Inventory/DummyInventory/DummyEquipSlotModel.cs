using System.Runtime.CompilerServices;
using Models.Models.DurabilityModel;
using Models.Models.EquipSlotModel;
using Models.Models.InventoryItemModel;
using Models.References.Inventory;

namespace Game.Battle.Inventory.DummyInventory
{
	public class DummyEquipSlotModel : IEquipSlotModel
	{
		[CompilerGenerated]
		private readonly EquipSlotDescription _003CDescription_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IInventoryItemModel _003CItemModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IDurabilityModel _003CDurabilityModel_003Ek__BackingField;

		public EquipSlotDescription Description
		{
			[CompilerGenerated]
			get
			{
				return _003CDescription_003Ek__BackingField;
			}
		}

		public IInventoryItemModel ItemModel
		{
			[CompilerGenerated]
			get
			{
				return _003CItemModel_003Ek__BackingField;
			}
		}

		public IDurabilityModel DurabilityModel
		{
			[CompilerGenerated]
			get
			{
				return _003CDurabilityModel_003Ek__BackingField;
			}
		}

		public bool IsBroken
		{
			get
			{
				return false;
			}
		}

		public DummyEquipSlotModel(EquipSlotDescription description)
		{
		}
	}
}
