using System.Runtime.CompilerServices;
using Models.Models.InventoryModel;
using Models.Models.InventorySlotModel;
using Models.Models.InventorySlotsModel;
using Models.Models.Roulette;
using Models.References.Inventory;

namespace Game.Battle.CollectionDialog
{
	public class ChipsInventoryModel : IInventoryModel
	{
		[CompilerGenerated]
		private readonly CharacterRouletteRewardModel _003CModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IInventorySlotsModel _003CSlots_003Ek__BackingField;

		public CharacterRouletteRewardModel Model
		{
			[CompilerGenerated]
			get
			{
				return _003CModel_003Ek__BackingField;
			}
		}

		public IInventorySlotsModel Slots
		{
			[CompilerGenerated]
			get
			{
				return _003CSlots_003Ek__BackingField;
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

		public ChipsInventoryModel(CharacterRouletteRewardModel model)
		{
		}

		public bool TryGetSlot(InventorySlotDescription slot, out IInventorySlotModel slotModel)
		{
			slotModel = null;
			return false;
		}
	}
}
