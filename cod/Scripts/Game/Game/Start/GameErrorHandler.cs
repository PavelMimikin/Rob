using Game.ExitScreen;
using Game.Global.Ban;
using Game.Global.Localization;
using Game.Screens.MainLogoScreen;
using Start;
using UnityEngine.Localization;

namespace Game.Start
{
	public class GameErrorHandler
	{
		private readonly LogoScreenView _logoScreenView;

		private readonly ErrorScreenView _errorScreenView;

		private readonly BanScreenView _banScreenView;

		private readonly BuiltInLocalization _builtInLocalization;

		private readonly BanReasonViewDescriptions _banReasonViewDescriptions;

		private readonly BuiltInModel _builtInModel;

		public GameErrorHandler(BuiltInModel builtInModel, ViewContainer viewContainer)
		{
		}

		public void ShowError(StartGameError result)
		{
		}

		private void LogError(StartGameError result)
		{
		}

		private void ShowAntiCheatViolation(StartGameError result, string localizedReason)
		{
		}

		private void ShowExitScreen(StartGameError result)
		{
		}

		private void ShowExitScreen(string error, string copyText)
		{
		}

		private string BuildScreenText(StartGameError result)
		{
			return null;
		}

		private string BuildLocalizedText(StartGameError result)
		{
			return null;
		}

		private string GetPreciseMessage(StartGameError result)
		{
			return null;
		}

		private LocalizedString GetCategoryText(StartGameErrorCategory category)
		{
			return null;
		}

		private static string BuildCopyText(StartGameError result)
		{
			return null;
		}
	}
}
