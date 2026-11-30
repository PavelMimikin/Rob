using Core.Pool;
using Core.Updater;

namespace Game.Battle.CollectionDialog
{
	public class ChipsInventoryModelUpdater : UpdaterPoolItem, IUpdater
	{
		private ChipsInventoryModel _inventoryModel;

		private int _previousValue;

		public ChipsInventoryModelUpdater Init(ChipsInventoryModel inventoryModel)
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
