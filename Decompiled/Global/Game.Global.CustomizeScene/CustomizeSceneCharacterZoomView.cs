using System;
using System.Collections.Generic;
using Cinemachine;
using CinemachineTPSO;
using UnityEngine;

namespace Game.Global.CustomizeScene;

public class CustomizeSceneCharacterZoomView<T> : MonoBehaviour, ISerializationCallbackReceiver
{
	[Serializable]
	public class CameraData
	{
		[field: SerializeField]
		public T CameraType { get; private set; }

		[field: SerializeField]
		public CinemachineVirtualCameraBase ZoomIn { get; private set; }

		[field: SerializeField]
		public CinemachineVirtualCameraBase ZoomOut { get; private set; }

		[field: SerializeField]
		public bool IsDefaultZoomZoomIn { get; private set; }
	}

	private readonly Dictionary<T, CameraData> _camerasData;

	[field: SerializeField]
	private ZoomCamera ZoomCamera { get; set; }

	[field: SerializeField]
	private CameraData[] CamerasData { get; set; }

	public float GetDefaultZoom(T cameraType)
	{
		return 0f;
	}

	public bool TryGetDefaultZoom(T cameraType, out float zoom)
	{
		zoom = default;
		return false;
	}

	public void SetCameraType(T cameraType)
	{
	}

	public void ZoomTo(float weight, bool force = false)
	{
	}

	public void OnBeforeSerialize()
	{
	}

	public void OnAfterDeserialize()
	{
	}
}
