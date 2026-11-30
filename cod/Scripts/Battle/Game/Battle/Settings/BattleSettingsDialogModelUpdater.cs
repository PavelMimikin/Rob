using Core.Pool;
using Core.Updater;
using Framework.Core.Now;
using Game.Global.SettingsDialog;

namespace Game.Battle.Settings
{
	public class BattleSettingsDialogModelUpdater : UpdaterPoolItem, IUpdater
	{
		private SettingsDialogModel _dialogModel;

		private IBattleEntitiesModel _battleEntitiesModel;

		private INow _now;

		public BattleSettingsDialogModelUpdater Init(SettingsDialogModel dialogModel, BattleModel battleModel)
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
