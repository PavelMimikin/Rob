using Core.Updater;
using Framework.Core.Now;
using Game.Global.SettingsDialog;

namespace Game.Battle.SideMenu
{
	public class BattleSuicideTimerModelUpdater : IUpdater
	{
		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly SettingsDialogModel _model;

		private readonly INow _now;

		public BattleSuicideTimerModelUpdater(IBattleEntitiesModel battleEntitiesModel, SettingsDialogModel model, INow now)
		{
		}

		public void Update()
		{
		}
	}
}
