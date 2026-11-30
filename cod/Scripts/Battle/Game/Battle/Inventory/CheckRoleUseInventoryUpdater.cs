using Core.Pool;
using Core.Updater;
using Models.Models.PrimitiveModel;
using Models.References.Battle;

namespace Game.Battle.Inventory
{
	public class CheckRoleUseInventoryUpdater : UpdaterPoolItem, IUpdater
	{
		private InventoryDialogModel _inventoryDialogModel;

		private IPrimitiveModel<PlayerRoleDescription> _role;

		public CheckRoleUseInventoryUpdater Init(InventoryDialogModel inventoryDialogModel, IPrimitiveModel<PlayerRoleDescription> role)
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
