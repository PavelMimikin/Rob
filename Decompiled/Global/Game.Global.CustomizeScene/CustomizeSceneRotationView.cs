using System;
using System.Collections.Generic;
using Kefir.InspectorAttributes;
using Models.Utils.Collections;
using UnityEngine;

namespace Game.Global.CustomizeScene;

public class CustomizeSceneRotationView<T> : MonoBehaviour, ISerializationCallbackReceiver, ICustomizeSceneRotationView
{
	[Serializable]
	public class RotateByCamera
	{
		[field: SerializeField]
		public T CameraType { get; private set; }

		[field: SerializeField]
		public float Rotation { get; private set; }
	}

	private readonly Dictionary<T, float> _rotationsByCameraType;

	[field: SerializeField]
	public RotateByCamera[] Rotates { get; private set; }

	[field: SerializeField]
	public Transform RotationContainer { get; private set; }

	[field: SerializeField]
	public float DefaultRotation { get; private set; }

	[field: Header("Scene")]
	[field: TooltipIcon("На какой угол повернется объект, если длина свайпа == высота экрана", null)]
	[field: SerializeField]
	public float RotationSensitivity { get; private set; }

	[field: TooltipIcon("Секунд до начала поворота при инпуте", null)]
	[field: SerializeField]
	[field: Range(0f, 1f)]
	public float SmoothTime { get; private set; }

	[field: TooltipIcon("Секунд до остановки объекта при экспоненциальном снижении скорости", null)]
	[field: SerializeField]
	public float InertiaTime { get; private set; }

	[field: TooltipIcon("Время возврата объекта в исходное положение в секундах. При 0 возврат мгновенный.", null)]
	[field: SerializeField]
	[field: Min(0f)]
	public float ResetRotationDuration { get; private set; }

	[field: TooltipIcon("Кривая возврата: X — доля времени от 0 до 1, Y — доля поворота от 0 до 1.", null)]
	[field: SerializeField]
	public AnimationCurve ResetRotationCurve { get; private set; }

	public ReadOnlyDictionaryNonAlloc<T, float> RotationsByCameraType { get; private set; }

	public void OnBeforeSerialize()
	{
	}

	public void OnAfterDeserialize()
	{
	}
}
