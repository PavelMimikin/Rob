using Core.Updater;
using Framework.Core.Now;
using Game.Battle.EntityModel.Player.Weapon;
using Models.Models.BattleCharacterStateModel;
using Models.Models.InventoryItemModel;
using Models.Models.QuickSlotSelectProgress;
using Models.References.Inventory;

namespace Game.Battle.Entities.BattleCharacter.Updaters
{
	public class CharacterSelectedItemModelUpdater : IUpdater
	{
		private readonly IInventoryItemModel _itemInHands;

		private readonly QuickSlotSelectProgressModel _quickSlotSelectProgress;

		private readonly SelectedItemModel _selectedItem;

		private readonly INow _now;

		private readonly IBattleCharacterStateModel _stateModel;

		public CharacterSelectedItemModelUpdater(IInventoryItemModel itemInHands, QuickSlotSelectProgressModel quickSlotSelectProgress, SelectedItemModel selectedItem, INow now, IBattleCharacterStateModel stateModel)
		{
		}

		public void Update()
		{
		}

		private long TakeInTime(InventoryItemDescription itemDescription)
		{
			return 0L;
		}
	}
}
