using Analytics.Providers;
using Core.Updater;
using Game.Global.Settings;

namespace Game.Global.Analytics
{
	public class GraphicsSettingsPerformanceAnalyticsUpdater : IUpdater
	{
		private readonly IFluentAnalyticsProvider _analyticsProvider;

		private readonly GlobalModel _globalModel;

		private bool _isFirstEventSent;

		private bool _gameSettingIsDirty;

		public GraphicsSettingsPerformanceAnalyticsUpdater(IFluentAnalyticsProvider analyticsProvider, GlobalModel globalModel)
		{
		}

		public void Update()
		{
		}

		private void SendEvent(GameSetting setting)
		{
		}

		private static int ConvertFrameRate(FrameRateSetting frameRate)
		{
			return 0;
		}
	}
}
