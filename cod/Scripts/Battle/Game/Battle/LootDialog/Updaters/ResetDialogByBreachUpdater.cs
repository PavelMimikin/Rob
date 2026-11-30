using Core.Pool;
using Core.Updater;
using Game.Shared.Models.Screens;
using Models.Models.BreachStateEntity;

namespace Game.Battle.LootDialog.Updaters
{
	public class ResetDialogByBreachUpdater : UpdaterPoolItem, IUpdater
	{
		private IScreenModel _dialogModel;

		private BreachStateEntityModel _breachStateEntityModel;

		public ResetDialogByBreachUpdater Init(IScreenModel dialogModel, BreachStateEntityModel breachStateEntityModel)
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
