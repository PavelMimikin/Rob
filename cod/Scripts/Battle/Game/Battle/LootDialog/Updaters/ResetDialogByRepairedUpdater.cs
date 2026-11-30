using Core.Pool;
using Core.Updater;
using Game.Shared.Models.Screens;
using Models.Models.BreachStateEntity;

namespace Game.Battle.LootDialog.Updaters
{
	public class ResetDialogByRepairedUpdater : UpdaterPoolItem, IUpdater
	{
		private int _entityId;

		private BattleModel _battleModel;

		private IScreenModel _dialogModel;

		private BreachStateEntityModel _breachStateEntityModel;

		public ResetDialogByRepairedUpdater Init(int entityId, BattleModel battleModel, IScreenModel dialogModel, BreachStateEntityModel breachStateEntityModel)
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
