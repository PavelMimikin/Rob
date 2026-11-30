using Content.ContentWrappers;

namespace Game.MainMenu
{
	public class TouchMainMenuScreenContent : InputDeviceMainMenuScreenContent
	{
		public LoadedComponentContent<MainMenuDialogView> MainMenuDialogView { get; private set; }

		protected override void InnerOnAfterDeserialize()
		{
		}
	}
}
