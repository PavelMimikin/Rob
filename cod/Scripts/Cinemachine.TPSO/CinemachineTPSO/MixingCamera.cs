using System.Collections.Generic;
using Cinemachine;
using UnityEngine;

namespace CinemachineTPSO
{
	public class MixingCamera : CinemachineVirtualCameraBase, ISerializationCallbackReceiver
	{
		[SerializeField]
		private List<CinemachineVirtualCameraBase> _cameras;

		[SerializeField]
		[HideInInspector]
		private List<float> _weights;

		private readonly Dictionary<ICinemachineCamera, int> _indexMap;

		private CameraState _state;

		public override Transform LookAt { get; set; }

		public override Transform Follow { get; set; }

		public override CameraState State
		{
			get
			{
				return default(CameraState);
			}
		}

		public List<CinemachineVirtualCameraBase> Cameras
		{
			get
			{
				return null;
			}
		}

		public List<float> Weights
		{
			get
			{
				return null;
			}
		}

		public override void OnTargetObjectWarped(Transform target, Vector3 positionDelta)
		{
		}

		public override void ForceCameraPosition(Vector3 pos, Quaternion rot)
		{
		}

		public override bool IsLiveChild(ICinemachineCamera vcam, bool dominantChildOnly = false)
		{
			return false;
		}

		public override void OnTransitionFromCamera(ICinemachineCamera fromCam, Vector3 worldUp, float deltaTime)
		{
		}

		public override void InternalUpdateCameraState(Vector3 worldUp, float deltaTime)
		{
		}

		void ISerializationCallbackReceiver.OnBeforeSerialize()
		{
		}

		void ISerializationCallbackReceiver.OnAfterDeserialize()
		{
		}
	}
}
