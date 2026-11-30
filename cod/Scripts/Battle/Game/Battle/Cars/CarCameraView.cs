using Cinemachine;
using UnityEngine;

namespace Game.Battle.Cars
{
	public class CarCameraView : MonoBehaviour
	{
		[field: SerializeField]
		public CinemachineVirtualCamera Camera { get; private set; }

		[field: SerializeField]
		public CameraSettingsView Base { get; private set; }

		[field: SerializeField]
		public CameraSettingsView Noise { get; private set; }

		[field: SerializeField]
		public bool DebugEnableCameraAccelerationEffectUpdater { get; private set; }

		[field: SerializeField]
		public bool DebugEnableCameraAccelerationWeightSpeedUpdater { get; private set; }
	}
}
