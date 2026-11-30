using Core.Updater;
using Game.Global.SkinCenter.UI.Views;

namespace Game.Global.Reputation
{
	public class ReputationGenderToggleSwitchViewUpdater : IUpdater
	{
		private readonly ReputationSceneModel _reputationSceneModel;

		private readonly SkinCenterGenderToggleSwitchView _view;

		public ReputationGenderToggleSwitchViewUpdater(ReputationDialogModel dialogModel, SkinCenterGenderToggleSwitchView view)
		{
		}

		public void Update()
		{
		}

		private void SetStateNoAnim()
		{
		}

		private int GetState()
		{
			return 0;
		}
	}
}
