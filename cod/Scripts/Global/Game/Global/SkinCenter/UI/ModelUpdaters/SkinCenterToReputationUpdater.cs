using Core.Updater;
using Game.Global.Reputation;
using Game.Global.SkinCenter.UI.Models;
using Game.Global.UI.SkinCenter;

namespace Game.Global.SkinCenter.UI.ModelUpdaters
{
	public class SkinCenterToReputationUpdater : IUpdater
	{
		private readonly GlobalModel _globalModel;

		private readonly SkinCenterDialogModel _dialogModel;

		private readonly ReputationDialogModel _reputationDialogModel;

		private readonly SkinCenterSceneModel _skinCenterSceneModel;

		private readonly SkinCenterConfirmModel _confirmModel;

		private readonly SkinCenterModel _skinCenterModel;

		public SkinCenterToReputationUpdater(GlobalModel globalModel, SkinCenterDialogModel dialogModel, SkinCenterModel skinCenterModel)
		{
		}

		public void Update()
		{
		}

		private void OnToReputation()
		{
		}
	}
}
