using System;
using Cinemachine;
using UnityEngine;

namespace Game.Battle
{
	public class AspectChangeController : MonoBehaviour
	{
		[Serializable]
		public struct TransformState
		{
			public Transform[] Transforms;

			public Vector3[] LocalPositions;

			public Vector3[] LocalRotations;
		}

		[Serializable]
		public struct VirtualCameraState
		{
			public CinemachineVirtualCamera[] VirtualCameras;

			public Vector2[] LensShifts;
		}

		public Vector2[] Resolutions;

		public TransformState[] TransformStates;

		public VirtualCameraState[] VirtualCameraStates;

		private int _width;

		private int _height;

		private void OnEnable()
		{
		}

		private void Update()
		{
		}

		private void UpdateAspect()
		{
		}

		private float[] GetAspects()
		{
			return null;
		}

		private static float GetAspect(Vector2 resolution)
		{
			return 0f;
		}

		private static float GetScreenAspect()
		{
			return 0f;
		}
	}
}
