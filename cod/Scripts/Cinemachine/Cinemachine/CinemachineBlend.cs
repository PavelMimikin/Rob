using UnityEngine;

namespace Cinemachine
{
	public class CinemachineBlend
	{
		public ICinemachineCamera CamA;

		public ICinemachineCamera CamB;

		public AnimationCurve BlendCurve;

		public float TimeInBlend;

		public float Duration;

		public float BlendWeight
		{
			get
			{
				return 0f;
			}
		}

		public bool IsValid
		{
			get
			{
				return false;
			}
		}

		public bool IsComplete
		{
			get
			{
				return false;
			}
		}

		public string Description
		{
			get
			{
				return null;
			}
		}

		public CameraState State
		{
			get
			{
				return default(CameraState);
			}
		}

		public bool Uses(ICinemachineCamera cam)
		{
			return false;
		}

		public CinemachineBlend(ICinemachineCamera a, ICinemachineCamera b, AnimationCurve curve, float duration, float t)
		{
		}

		public void UpdateCameraState(Vector3 worldUp, float deltaTime)
		{
		}
	}
}
