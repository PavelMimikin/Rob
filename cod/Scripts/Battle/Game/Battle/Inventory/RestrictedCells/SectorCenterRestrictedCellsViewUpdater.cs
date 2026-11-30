using Core.Pool;
using Core.Updater;
using Models.Models.BattleCharacter;
using Models.References.Realm;

namespace Game.Battle.Inventory.RestrictedCells
{
	public class SectorCenterRestrictedCellsViewUpdater : UpdaterPoolItem, IUpdater
	{
		private BattleCharacterModel _player;

		private InventoryDragAndDropModel _dragAndDropModel;

		private SectorDescription _sectorDescription;

		private InventoryDropMessageView _view;

		private bool _isActive;

		public SectorCenterRestrictedCellsViewUpdater Init(BattleCharacterModel player, InventoryDragAndDropModel dragModel, SectorDescription sector, InventoryDropMessageView view)
		{
			return null;
		}

		protected override void OnUpdate()
		{
		}

		protected override void Dispose()
		{
		}

		void IUpdater.Update()
		{
		}
	}
}
