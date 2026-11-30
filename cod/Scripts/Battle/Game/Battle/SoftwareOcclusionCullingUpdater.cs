using Core.Updater;
using Game.Global;
using Game.Global.Settings;
using Utils.SoftwareOcclusionCulling;
using Utils.SoftwareOcclusionCulling.Data;

namespace Game.Battle
{
	public class SoftwareOcclusionCullingUpdater : IUpdater
	{
		private readonly SoftwareOcclusionCullingController _softwareOcclusionCullingController;

		private readonly BattleModel _battleModel;

		private readonly GlobalModel _globalModel;

		private readonly InBattleSettingsModel _inBattleSettingsModel;

		private readonly SoftwareOcclusionCullingSettings _softwareOcclusionCullingSettings;

		public SoftwareOcclusionCullingUpdater(SoftwareOcclusionCullingController softwareOcclusionCullingController, SoftwareOcclusionCullingData[] softwareOcclusionCullingDataViews, BattleModel battleModel, GlobalModel globalModel, InBattleSettingsModel inBattleSettingsModel, SoftwareOcclusionCullingSettings softwareOcclusionCullingSettings)
		{
		}

		public void Update()
		{
		}
	}
}
