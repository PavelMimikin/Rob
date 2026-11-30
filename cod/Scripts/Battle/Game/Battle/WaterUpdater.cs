using Core.Updater;
using Game.Global.Settings;
using Utils.Builder.Content.Water.Scripts;
using Utils.Builder.Content.Water.Scripts.QuadTree;

namespace Game.Battle
{
	public class WaterUpdater : IUpdater
	{
		private readonly WaterController _waterController;

		private readonly InBattleSettingsModel _inBattleSettingsModel;

		private readonly WaterQuadTreeQualitySettings _waterQuadTreeQualitySettings;

		public WaterUpdater(WaterController waterController, InBattleSettingsModel inBattleSettingsModel, WaterQuadTreeQualitySettings waterQuadTreeQualitySettings)
		{
		}

		public void Update()
		{
		}
	}
}
