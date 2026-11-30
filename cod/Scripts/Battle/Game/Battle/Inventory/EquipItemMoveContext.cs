using System.Runtime.CompilerServices;
using Game.Global.Inventory.Reveal.Models;
using Models.Models.EquipAmmoModel;
using Models.Models.EquipSlotModel;
using Models.Models.InventoryItemModel;
using Models.References.Inventory;

namespace Game.Battle.Inventory
{
	public class EquipItemMoveContext : IItemMoveContext
	{
		[CompilerGenerated]
		private readonly IEquipAmmoModel _003CAmmoModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IEquipSlotModel _003CSlot_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InventorySlotDescription _003CEmptyInventorySlotDescription_003Ek__BackingField;

		public IEquipAmmoModel AmmoModel
		{
			[CompilerGenerated]
			get
			{
				return _003CAmmoModel_003Ek__BackingField;
			}
		}

		public IEquipSlotModel Slot
		{
			[CompilerGenerated]
			get
			{
				return _003CSlot_003Ek__BackingField;
			}
		}

		public InventorySlotDescription EmptyInventorySlotDescription
		{
			[CompilerGenerated]
			get
			{
				return _003CEmptyInventorySlotDescription_003Ek__BackingField;
			}
		}

		public IInventoryItemModel ItemModel
		{
			get
			{
				return null;
			}
		}

		public IRevealContainerModel RevealContainerModel
		{
			get
			{
				return null;
			}
		}

		public bool Revealed
		{
			get
			{
				return false;
			}
		}

		public int Count
		{
			get
			{
				return 0;
			}
		}

		public int Ammo
		{
			get
			{
				return 0;
			}
		}

		public int Durability
		{
			get
			{
				return 0;
			}
		}

		public int CumulativePoints
		{
			get
			{
				return 0;
			}
		}

		public EquipItemMoveContext(IEquipAmmoModel ammoModel, IEquipSlotModel slot)
		{
		}

		public EquipItemMoveContext(IEquipAmmoModel ammoModel, IEquipSlotModel slot, InventorySlotDescription emptyInventorySlotDescription)
		{
		}
	}
}
