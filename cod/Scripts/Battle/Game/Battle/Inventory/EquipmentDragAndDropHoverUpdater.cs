using Core.Pool;
using Core.Updater;

namespace Game.Battle.Inventory
{
	public class EquipmentDragAndDropHoverUpdater : UpdaterPoolItem, IUpdater
	{
		private InventoryDragAndDropModel _model;

		private EquipsUiView _equipsUiView;

		private EquipItemMoveContext[] _equipItemContexts;

		private IItemMoveContext _hover;

		public EquipmentDragAndDropHoverUpdater Init(InventoryDragAndDropModel model, EquipsUiView equipsUiView, EquipItemMoveContext[] equipItemContexts)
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
