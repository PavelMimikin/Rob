using Core.Updater;
using Framework.Core.Now;
using Game.Global;
using Game.Global.Models;
using Game.Global.SettingsDialog;

namespace Game.Realm
{
	public class RealmSuicideTimerModelUpdater : IUpdater
	{
		private readonly RegionUserModel _regionUserModel;

		private readonly SettingsDialogModel _model;

		private readonly INow _now;

		public RealmSuicideTimerModelUpdater(GlobalModel globalModel)
		{
		}

		public void Update()
		{
		}
	}
}
