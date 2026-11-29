using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Inputs;
using UnityEngine;

namespace Game;

[CreateAssetMenu(fileName = "CanvasScalerViewDescription", menuName = "ScriptableObjects/ViewDescription/CanvasScalerViewDescription")]
public class CanvasScalerViewDescription : ScriptableObject, ISerializationCallbackReceiver
{
	[Serializable]
	private class DeviceCanvasScaler : ISerializationCallbackReceiver
	{
		[SerializeField]
		[HideInInspector]
		private string _title;

		[field: SerializeField]
		public DeviceId DeviceId { get; private set; }

		[field: SerializeField]
		public Vector2 ReferenceResolution
		{
			[CompilerGenerated]
			get
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				return field;
			}
			[CompilerGenerated]
			private set
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				field = value;
			}
		}

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
		}
	}

	[SerializeField]
	private DeviceCanvasScaler[] _deviceCanvasScalers;

	private readonly Dictionary<DeviceId, Vector2> _referenceResolutions;

	public Vector2 GetReferenceResolution(DeviceId deviceId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return default;
	}

	public void OnBeforeSerialize()
	{
	}

	public void OnAfterDeserialize()
	{
	}
}
