using Core.Updater;
using Game.Global.CustomizeScene;

namespace Game.Global.Reputation
{
	public class ReputationRotationSceneModelUpdater : IUpdater
	{
		private readonly CharacterRotationModel _characterRotationModel;

		private readonly ReputationSceneModel _reputationSceneModel;

		private readonly ReputationSceneView _sceneView;

		public ReputationRotationSceneModelUpdater(ReputationDialogModel dialogModel, ReputationSceneView view)
		{
		}

		public void Update()
		{
		}
	}
}
