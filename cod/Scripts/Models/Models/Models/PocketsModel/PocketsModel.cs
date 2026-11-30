using System.Runtime.CompilerServices;
using Models.Data;
using Models.Models.EquipSlotModel;
using Models.Models.InventoryItemModel;
using Models.Models.PocketSlotModel;
using Models.Models.PocketSlotsModel;
using Models.References.Inventory;

namespace Models.Models.PocketsModel
{
	public class PocketsModel : IPocketsModel
	{
		private readonly IInventoryItemModel _beltItemModel;

		private readonly int _startPocketsCount;

		[CompilerGenerated]
		private readonly IPocketSlotsModel _003CSlots_003Ek__BackingField;

		private InventoryItemDescription BeltItem
		{
			get
			{
				return null;
			}
		}

		public int StartPocketsCount
		{
			get
			{
				return 0;
			}
		}

		private int AdditionalSlotsCount
		{
			get
			{
				return 0;
			}
		}

		public int Count
		{
			get
			{
				return 0;
			}
		}

		public IPocketSlotsModel Slots
		{
			[CompilerGenerated]
			get
			{
				return _003CSlots_003Ek__BackingField;
			}
		}

		public PocketsModel(PocketsData data, IEquipSlotModel beltSlotModel, int startPocketsCount)
		{
		}

		public bool TryGetSlot(PocketSlotDescription slot, out IPocketSlotModel model)
		{
			model = null;
			return false;
		}

		private bool IsSlotInBelt(PocketSlotDescription slot)
		{
			return false;
		}
	}
}
