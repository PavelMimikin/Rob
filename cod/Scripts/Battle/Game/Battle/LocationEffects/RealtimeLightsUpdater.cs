using Core.Updater;
using Game.Global.Settings;
using Utils.RealtimeLights;

namespace Game.Battle.LocationEffects
{
	public class RealtimeLightsUpdater : IUpdater
	{
		private readonly RealtimeLightsController _realtimeLightsController;

		private readonly InBattleSettingsModel _inBattleSettingsModel;

		public RealtimeLightsUpdater(RealtimeLightsController realtimeLightsController, InBattleSettingsModel inBattleSettingsModel)
		{
		}

		public void Update()
		{
		}
	}
}
