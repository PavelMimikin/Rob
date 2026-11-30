using Cinemachine;
using Game.Global.CustomizeScene;
using Game.Global.SkinCenter.Scene;
using Game.Global.UI.SkinCenter;

namespace GGame.Global.SkinCenter.Scene
{
	public class SkinCenterSceneViewAdapter : ICameraBrainSceneViewAdapter<SkinCenterCameraType>
	{
		private readonly SkinCenterSceneView _sceneView;

		public CinemachineBrain Brain
		{
			get
			{
				return null;
			}
		}

		public SkinCenterSceneViewAdapter(SkinCenterSceneView sceneView)
		{
		}

		public void SetCameraTypeState(SkinCenterCameraType cameraType)
		{
		}

		public float GetTransparencyHorizonLevel(SkinCenterCameraType cameraType)
		{
			return 0f;
		}

		public void ApplyTransparencyHorizonLevel(float level)
		{
		}
	}
}
