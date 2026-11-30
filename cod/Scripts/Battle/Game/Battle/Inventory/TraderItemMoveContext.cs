using System.Runtime.CompilerServices;
using Game.Battle.TraderInventory;
using Game.Global.Inventory.Reveal.Models;
using Models.Models.InventoryItemModel;
using Models.Models.InventoryModel;
using Models.Models.InventorySlotModel;

namespace Game.Battle.Inventory
{
	public class TraderItemMoveContext : IInventoryItemMoveContext, IItemMoveContext
	{
		[CompilerGenerated]
		private readonly IInventorySlotModel _003CSlot_003Ek__BackingField;

		[CompilerGenerated]
		private readonly BuyItemSlotModel _003CBuyItemSlotModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TraderInventoryModel _003CTraderInventory_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IInventoryModel _003CInventory_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CEntityId_003Ek__BackingField;

		public IInventorySlotModel Slot
		{
			[CompilerGenerated]
			get
			{
				return _003CSlot_003Ek__BackingField;
			}
		}

		public BuyItemSlotModel BuyItemSlotModel
		{
			[CompilerGenerated]
			get
			{
				return _003CBuyItemSlotModel_003Ek__BackingField;
			}
		}

		public TraderInventoryModel TraderInventory
		{
			[CompilerGenerated]
			get
			{
				return _003CTraderInventory_003Ek__BackingField;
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

		public int EntityId
		{
			[CompilerGenerated]
			get
			{
				return _003CEntityId_003Ek__BackingField;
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

		public TraderItemMoveContext(TraderInventoryModel inventory, IInventorySlotModel slot)
		{
		}

		public int GetBuyCount(bool alwaysFullStack)
		{
			return 0;
		}
	}
}
