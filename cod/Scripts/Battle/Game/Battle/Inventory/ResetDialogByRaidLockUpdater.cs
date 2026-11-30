using Core.Pool;
using Core.Updater;
using Framework.Core.Now;
using Models.Models.DefenseBlock;

namespace Game.Battle.Inventory
{
	public class ResetDialogByRaidLockUpdater : UpdaterPoolItem, IUpdater
	{
		private InventoryDialogModel _inventoryDialogModel;

		private INow _now;

		private DefenseBlockPublicModel _defenseBlockPublicModel;

		public ResetDialogByRaidLockUpdater Init(InventoryDialogModel inventoryDialogModel, DefenseBlockPublicModel defenseBlockPublicModel, INow now)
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
