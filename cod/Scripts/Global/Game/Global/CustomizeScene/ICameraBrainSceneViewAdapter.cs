using Cinemachine;

namespace Game.Global.CustomizeScene
{
	public interface ICameraBrainSceneViewAdapter<in TCameraType>
	{
		CinemachineBrain Brain { get; }

		void SetCameraTypeState(TCameraType cameraType);

		float GetTransparencyHorizonLevel(TCameraType cameraType);

		void ApplyTransparencyHorizonLevel(float level);
	}
}
