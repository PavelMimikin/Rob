using Core.Pool;
using Core.Updater;
using Models.Models.BattleCharacter;
using Models.Models.WorldEntities;

namespace Game.Battle.Inventory.RestrictedCells
{
	public class ExternalRestrictedItemViewUpdater : UpdaterPoolItem, IUpdater
	{
		private InventoryDropMessageView _messageView;

		private InventoryDragAndDropModel _dragAndDropModel;

		private WorldEntitiesModel _worldEntitiesModel;

		private CurrentInventoryModel _currentInventoryModel;

		private BattleCharacterModel _battleCharacterModel;

		private bool? _isMessageActive;

		public ExternalRestrictedItemViewUpdater Init(InventoryDropMessageView messageView, InventoryDragAndDropModel dragAndDropModel, WorldEntitiesModel worldEntitiesModel, CurrentInventoryModel currentInventoryModel, BattleCharacterModel battleCharacterModel)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		protected override void OnUpdate()
		{
		}

		void IUpdater.Update()
		{
		}
	}
}
