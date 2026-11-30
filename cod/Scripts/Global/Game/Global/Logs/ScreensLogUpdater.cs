using Core.Updater;
using Game.Global.Models.Screens;
using Game.Shared.Models.Screens;

namespace Game.Global.Logs
{
	public class ScreensLogUpdater : IUpdater
	{
		private const string _sentryCurrentKey = "game.screen.current";

		private const string _sentryLastKey = "game.screen.last";

		private readonly ScreensModel _screensModel;

		private IScreenModel _currentScreen;

		public ScreensLogUpdater(ScreensModel screensModel)
		{
		}

		public void Update()
		{
		}

		private void SetSentryData(IScreenModel current, IScreenModel last)
		{
		}
	}
}
