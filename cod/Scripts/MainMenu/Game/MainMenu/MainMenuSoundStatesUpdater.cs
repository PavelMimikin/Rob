using Core.Updater;
using Game.Global.Reputation;
using Game.Global.Sounds;
using Game.Global.UI.SkinCenter;

namespace Game.MainMenu
{
	public class MainMenuSoundStatesUpdater : IUpdater
	{
		private readonly SpaceSoundModel _spaceSoundModel;

		private readonly SkinCenterDialogModel _skinCenterModel;

		private readonly ReputationDialogModel _reputationModel;

		public MainMenuSoundStatesUpdater(SpaceSoundModel spaceSoundModel, SkinCenterDialogModel skinCenterModel, ReputationDialogModel reputationModel)
		{
		}

		public void Update()
		{
		}

		private SpaceSoundStates GetState()
		{
			return SpaceSoundStates.None;
		}
	}
}
