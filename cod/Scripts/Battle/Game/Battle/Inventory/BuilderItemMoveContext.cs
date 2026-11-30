using System.Runtime.CompilerServices;
using Game.Battle.Builder;
using Game.Global.Inventory.Reveal.Models;
using Models.Models.InventoryItemModel;

namespace Game.Battle.Inventory
{
	public class BuilderItemMoveContext : IItemMoveContext
	{
		public readonly BuilderSlotModel SlotModel;

		[CompilerGenerated]
		private readonly IInventoryItemModel _003CItemModel_003Ek__BackingField;

		public int EntityId
		{
			get
			{
				return 0;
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

		public BuilderItemMoveContext(BuilderSlotModel slotModel)
		{
		}
	}
}
