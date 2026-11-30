using Core.Updater;
using Framework.Core.Now;
using Models.Models.ItemActionProcess;
using Models.Models.ItemInHands;
using Models.Models.QuickSlots;
using Models.Models.SelectedQuickSlot;

namespace Game.Battle.Entities.BattleCharacter.Equipment
{
	public class CharacterUseItemModelUpdater : IUpdater
	{
		private readonly CharacterUseItemModel _useItemModel;

		private readonly ItemActionProcessModel _itemActionProcessModel;

		private readonly INow _now;

		private readonly ItemInHandsModel _itemInHandsModel;

		private readonly SelectedQuickSlotModel _selectedQuickSlotModel;

		private readonly QuickSlotsModel _quickSlotsModel;

		private bool _isInCast;

		private long _startTs;

		public CharacterUseItemModelUpdater(CharacterUseItemModel useItemModel, ItemActionProcessModel itemActionProcessModel, INow now, ItemInHandsModel itemInHandsModel)
		{
		}

		public void Update()
		{
		}
	}
}
