using Core.Pool;
using Core.Updater;

namespace Game.Battle.Inventory
{
	public class PocketDragAndDropHoverUpdater : UpdaterPoolItem, IUpdater
	{
		private InventoryDragAndDropModel _model;

		private PocketsUiView _pocketsUiView;

		private PocketItemMoveContext[] _pocketsContexts;

		private IItemMoveContext _hover;

		public PocketDragAndDropHoverUpdater Init(InventoryDragAndDropModel model, PocketsUiView pocketsUiView, PocketItemMoveContext[] pocketsContexts)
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
