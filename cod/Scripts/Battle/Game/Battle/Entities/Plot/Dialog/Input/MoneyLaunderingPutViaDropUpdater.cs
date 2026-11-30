using Core.Pool;
using Core.Updater;
using Game.Battle.EntityModel.Plot;
using Game.Battle.Inventory;
using Game.Global.Localization;
using Game.Shared.Models;

namespace Game.Battle.Entities.Plot.Dialog.Input
{
	public class MoneyLaunderingPutViaDropUpdater : UpdaterPoolItem, IUpdater
	{
		private InventoryDragAndDropModel _inventoryDragAndDropModel;

		private ClientMoneyWorkbenchModel _clientWorkbenchModel;

		private DropAreaView _dropArea;

		private int _modelEntityId;

		private ItemMoveModel _itemMoveModel;

		private PersonalNotificationModel _notification;

		private ExchangeMoneyLocalization _localization;

		public MoneyLaunderingPutViaDropUpdater Init(int modelModelEntityId, InventoryDragAndDropModel inventoryDragAndDropModel, ClientMoneyWorkbenchModel clientWorkbenchModel, DropAreaView dropArea, ItemMoveModel itemMoveModel, PersonalNotificationModel notification, ExchangeMoneyLocalization localization)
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
