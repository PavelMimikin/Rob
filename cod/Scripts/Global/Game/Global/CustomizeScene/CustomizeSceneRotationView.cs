using System;
using System.Collections.Generic;
using Models.Utils.Collections;
using UnityEngine;

namespace Game.Global.CustomizeScene
{
	public class CustomizeSceneRotationView<T> : MonoBehaviour, ISerializationCallbackReceiver, ICustomizeSceneRotationView
	{
		[Serializable]
		public class RotateByCamera
		{
			public T CameraType { get; private set; }

			public float Rotation { get; private set; }
		}

		private readonly Dictionary<T, float> _rotationsByCameraType;

		public RotateByCamera[] Rotates { get; private set; }

		public Transform RotationContainer { get; private set; }

		public float DefaultRotation { get; private set; }

		public float RotationSensitivity { get; private set; }

		public float SmoothTime { get; private set; }

		public float InertiaTime { get; private set; }

		public float ResetRotationDuration { get; private set; }

		public AnimationCurve ResetRotationCurve { get; private set; }

		public ReadOnlyDictionaryNonAlloc<T, float> RotationsByCameraType { get; private set; }

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
		}
	}
}
