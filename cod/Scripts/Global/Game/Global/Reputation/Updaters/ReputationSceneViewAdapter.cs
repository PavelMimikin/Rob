using Cinemachine;
using Game.Global.CustomizeScene;

namespace Game.Global.Reputation.Updaters
{
	public class ReputationSceneViewAdapter : ICameraBrainSceneViewAdapter<ReputationCameraType>
	{
		private readonly ReputationSceneView _sceneView;

		public CinemachineBrain Brain
		{
			get
			{
				return null;
			}
		}

		public ReputationSceneViewAdapter(ReputationSceneView sceneView)
		{
		}

		public void SetCameraTypeState(ReputationCameraType cameraType)
		{
		}

		public float GetTransparencyHorizonLevel(ReputationCameraType cameraType)
		{
			return 0f;
		}

		public void ApplyTransparencyHorizonLevel(float level)
		{
		}
	}
}
