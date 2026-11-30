using System.Runtime.CompilerServices;
using Game.Global.Inventory.Reveal.Models;
using Models.Models.InventoryItemModel;
using Models.Models.InventoryModel;
using Models.Models.InventorySlotModel;
using Models.References.Inventory;

namespace Game.Battle.Inventory
{
	public class InventoryItemMoveContext : IInventoryItemMoveContext, IItemMoveContext
	{
		[CompilerGenerated]
		private readonly IInventoryModel _003CInventory_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IInventorySlotModel _003CSlot_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IRevealContainerModel _003CRevealContainerModel_003Ek__BackingField;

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

		public IInventoryItemModel ItemModel
		{
			get
			{
				return null;
			}
		}

		public IRevealContainerModel RevealContainerModel
		{
			[CompilerGenerated]
			get
			{
				return _003CRevealContainerModel_003Ek__BackingField;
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

		public InventoryItemMoveContext(IRevealContainerModel revealContainerModel, IInventoryModel inventory, IInventorySlotModel slot)
		{
		}

		public InventoryItemMoveContext(IRevealContainerModel revealContainerModel, IInventoryModel inventory, InventorySlotDescription slotDescription)
		{
		}
	}
}
