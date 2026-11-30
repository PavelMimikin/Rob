using Core.Updater;
using Game.Global.Settings;
using Utils.ShadowsCullingSystem;

namespace Game.Battle
{
	public class ShadowsCullingUpdater : IUpdater
	{
		private readonly ShadowsCullingController _shadowsCullingController;

		private readonly InBattleSettingsModel _inBattleSettingsModel;

		private readonly GameSettingsModel _gameSettingsModel;

		public ShadowsCullingUpdater(ShadowsCullingController shadowsCullingController, ShadowsCullingDataView[] shadowsCullingDataViews, InBattleSettingsModel inBattleSettingsModel)
		{
		}

		public void Update()
		{
		}
	}
}
