using Core.Pool;
using Core.Updater;
using Game.Shared.Models.Screens;
using Models.Models.InteractableObjectOpened;

namespace Game.Battle.Inventory
{
	public class InventoryCloseOnInteractableObjectUpdater : UpdaterPoolItem, IUpdater
	{
		private InteractableObjectOpenedModel _model;

		private ScreenModel _dialogModel;

		private bool _isOpened;

		public InventoryCloseOnInteractableObjectUpdater Init(InteractableObjectOpenedModel model, ScreenModel dialogModel)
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
