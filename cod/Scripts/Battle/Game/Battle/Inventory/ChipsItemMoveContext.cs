using System.Runtime.CompilerServices;
using Game.Battle.CollectionDialog;
using Game.Global.Inventory.Reveal.Models;
using Models.Models.InventoryItemModel;
using Models.Models.InventoryModel;
using Models.Models.InventorySlotModel;
using Models.References.Inventory;

namespace Game.Battle.Inventory
{
	public class ChipsItemMoveContext : IInventoryItemMoveContext, IItemMoveContext
	{
		[CompilerGenerated]
		private readonly int _003CEntityId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ChipsInventoryModel _003CChipsInventory_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IInventorySlotModel _003CSlot_003Ek__BackingField;

		public IInventoryModel Inventory
		{
			get
			{
				return null;
			}
		}

		public int EntityId
		{
			[CompilerGenerated]
			get
			{
				return _003CEntityId_003Ek__BackingField;
			}
		}

		public ChipsInventoryModel ChipsInventory
		{
			[CompilerGenerated]
			get
			{
				return _003CChipsInventory_003Ek__BackingField;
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

		public ChipsItemMoveContext(int entityId, ChipsInventoryModel inventory, InventorySlotDescription slotDescription)
		{
		}
	}
}
