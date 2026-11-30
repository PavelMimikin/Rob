using Cinemachine;
using UnityEngine;

namespace CinemachineTPSO
{
	public class ZoomCamera : MixingCamera
	{
		[SerializeField]
		private float _zoomSpeed;

		[SerializeField]
		private float _zoomPowerSpeed;

		[SerializeField]
		[HideInInspector]
		private float _zoom;

		private CinemachineVirtualCameraBase _zoomInCamera;

		private CinemachineVirtualCameraBase _zoomOutCamera;

		private bool _hasZoomInCamera;

		private bool _hasZoomOutCamera;

		public float Zoom
		{
			get
			{
				return 0f;
			}
		}

		public void SetZoomInCamera(CinemachineVirtualCameraBase vcam)
		{
		}

		public void SetZoomOutCamera(CinemachineVirtualCameraBase vcam)
		{
		}

		public void SetZoom(float weight, bool force)
		{
		}
	}
}
