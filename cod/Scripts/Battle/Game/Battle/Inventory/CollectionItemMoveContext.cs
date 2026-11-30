using System.Runtime.CompilerServices;
using Core;
using Game.Battle.CollectionDialog;
using Game.Global.Inventory.Reveal.Models;
using Models.Models.InventoryItemModel;
using Models.Models.InventoryModel;
using Models.Models.InventorySlotModel;
using Models.References.Collection;
using Models.References.Inventory;

namespace Game.Battle.Inventory
{
	public class CollectionItemMoveContext : IInventoryItemMoveContext, IItemMoveContext
	{
		private readonly EnumValue<CollectionTableSlotDescription> _collectionTableSlot;

		[CompilerGenerated]
		private readonly int _003CEntityId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IInventoryModel _003CInventory_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IInventorySlotModel _003CSlot_003Ek__BackingField;

		private readonly CollectionInventoryStackModel _collectionInventoryStackModel;

		public int EntityId
		{
			[CompilerGenerated]
			get
			{
				return _003CEntityId_003Ek__BackingField;
			}
		}

		public IInventoryModel Inventory
		{
			[CompilerGenerated]
			get
			{
				return _003CInventory_003Ek__BackingField;
			}
		}

		public IInventorySlotModel Slot
		{
			[CompilerGenerated]
			get
			{
				return _003CSlot_003Ek__BackingField;
			}
		}

		public CollectionTableSlotDescription CollectionTableSlotDescription
		{
			get
			{
				return null;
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

		public CollectionItemSlotDescription CollectionSlotDescription
		{
			get
			{
				return null;
			}
		}

		public int Count
		{
			get
			{
				return 0;
			}
		}

		public int NeedCount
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

		public bool IsFull
		{
			get
			{
				return false;
			}
		}

		public CollectionItemMoveContext(CollectionInventoryModel inventory, InventorySlotDescription slotDescription, EnumValue<CollectionTableSlotDescription> collectionTableSlot)
		{
		}
	}
}
