using Core.Updater;
using Game.Global.Reputation;
using Game.Global.SpaceState;
using Game.Global.UI.SkinCenter;
using Game.Shared.Models.Screens;

namespace Game.Global.Sounds
{
	public class SoundStateModelUpdater : IUpdater
	{
		private readonly SpaceSoundModel _spaceSoundModel;

		private readonly IScreenModel _skinCenterModel;

		private readonly IScreenModel _reputationModel;

		private readonly IScreenModel _sideMenuModel;

		private readonly SpaceSoundStates _defaultState;

		private readonly SpaceStatesViewDescription _spaceStatesViewDescription;

		public SoundStateModelUpdater(SpaceSoundModel spaceSoundModel, SkinCenterDialogModel skinCenterModel, ReputationDialogModel reputationModel, IScreenModel sideMenuModel, SpaceSoundStates defaultState)
		{
		}

		public void Update()
		{
		}

		private SpaceSoundStates GetState()
		{
			return SpaceSoundStates.None;
		}

		protected virtual SpaceSoundStates GetDefaultState()
		{
			return SpaceSoundStates.None;
		}
	}
}
