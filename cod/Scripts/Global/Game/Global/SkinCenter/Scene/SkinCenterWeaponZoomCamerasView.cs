using Cinemachine;
using UnityEngine;

namespace Game.Global.SkinCenter.Scene
{
	public class SkinCenterWeaponZoomCamerasView : MonoBehaviour
	{
		[field: SerializeField]
		public CinemachineVirtualCamera ZoomInCamera { get; private set; }

		[field: SerializeField]
		public CinemachineVirtualCamera ZoomOutCamera { get; private set; }

		[field: SerializeField]
		public float CameraSwitchPowerSpeed { get; private set; }

		[field: SerializeField]
		public float CameraSwitchSpeed { get; private set; }

		public void SetZoomInDistance(float distance)
		{
		}

		public void SetZoomOutDistance(float distance)
		{
		}
	}
}
