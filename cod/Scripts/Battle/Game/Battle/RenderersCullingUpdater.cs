using Core.Updater;
using Game.Global.Settings;
using Utils.RenderersCullingSystem;

namespace Game.Battle
{
	public class RenderersCullingUpdater : IUpdater
	{
		private readonly RenderersCullingController _renderersCullingController;

		private readonly InBattleSettingsModel _inBattleSettingsModel;

		public RenderersCullingUpdater(RenderersCullingController renderersCullingController, RenderersCullingDataView[] renderersDataViews, RenderersVisibility visibility, InBattleSettingsModel inBattleSettingsModel)
		{
		}

		public void Update()
		{
		}
	}
}
