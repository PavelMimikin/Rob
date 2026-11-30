using System.Runtime.CompilerServices;
using Game.Battle.Inventory;
using Game.Global.Inventory.Reveal.Models;
using Models.Models.InventoryItemModel;
using Models.References;

namespace Game.Battle.EntityModel.VehicleBench
{
	public class CarBenchItemMoveContext : IItemMoveContext
	{
		[CompilerGenerated]
		private readonly CarBenchSlotModel _003CSlotModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IInventoryItemModel _003CItemModel_003Ek__BackingField;

		public int EntityId
		{
			get
			{
				return 0;
			}
		}

		public CarBenchSlotModel SlotModel
		{
			[CompilerGenerated]
			get
			{
				return _003CSlotModel_003Ek__BackingField;
			}
		}

		public PlotCarSlotDescription SlotDescription
		{
			get
			{
				return null;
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

		public CarBenchItemMoveContext(CarBenchSlotModel slotModel)
		{
		}
	}
}
