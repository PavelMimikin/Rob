using System.Runtime.CompilerServices;
using Models.Models.CollectionTableModel;
using Models.Models.InventoryModel;
using Models.Models.InventorySlotModel;
using Models.Models.InventorySlotsModel;
using Models.References.Collection;
using Models.References.Inventory;

namespace Game.Battle.CollectionDialog
{
	public class CollectionInventoryModel : IInventoryModel
	{
		private readonly ICollectionTableModel _collectionModel;

		private readonly CollectionSlotsModel _slots;

		[CompilerGenerated]
		private readonly int _003CId_003Ek__BackingField;

		public int Id
		{
			[CompilerGenerated]
			get
			{
				return _003CId_003Ek__BackingField;
			}
		}

		public InventoryCellsSizeDescription Description
		{
			get
			{
				return null;
			}
		}

		public int LinesCount
		{
			get
			{
				return 0;
			}
		}

		public int TakeOnlyLinesCount
		{
			get
			{
				return 0;
			}
		}

		public IInventorySlotsModel Slots
		{
			get
			{
				return null;
			}
		}

		public CollectionInventoryModel(int id, ICollectionTableModel collectionModel)
		{
		}

		public bool TryGetSlot(InventorySlotDescription slot, out IInventorySlotModel slotModel)
		{
			slotModel = null;
			return false;
		}

		public CollectionInventorySlotModel GetSlot(InventorySlotDescription description)
		{
			return null;
		}

		public CollectionDescription CollectionDescription(CollectionTableSlotDescription tableSlotDescription)
		{
			return null;
		}

		public void SetCollectionTableSlot(CollectionTableSlotDescription collectionTableSlot)
		{
		}
	}
}
