using Core.Updater;
using Models.Models.CustomizationModel;
using Utils.UiState;

namespace Game.MainMenu
{
	public class MainMenuSelectedGenderViewUpdater : IUpdater
	{
		private readonly ICustomizationModel _customization;

		private readonly StateElementBase _mainMenuCustomizationState;

		public MainMenuSelectedGenderViewUpdater(ICustomizationModel customization, StateElementBase mainMenuCustomizationState)
		{
		}

		public void Update()
		{
		}
	}
}
