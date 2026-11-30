using System;
using ColorTheme;
using Game.Battle.Map;
using UnityEngine;
using UnityEngine.UIElements;

namespace Game.Battle.Markers.Markers3D
{
	[Serializable]
	public class Marker3DViewDescription : ISerializationCallbackReceiver
	{
		[SerializeField]
		[HideInInspector]
		private string _title;

		[Tooltip("Максимальная дистанция с которой видно маркер.")]
		[SerializeField]
		[Min(0f)]
		private float _visibleDistance;

		[field: SerializeField]
		[field: FilterEnumField]
		public MapMarkerType Marker { get; private set; }

		[field: SerializeField]
		public bool CanCreate3DMarker { get; private set; }

		[field: SerializeField]
		public Sprite Sprite { get; private set; }

		[field: SerializeField]
		public PaletteColor Color { get; private set; }

		[field: SerializeField]
		public float MinScale { get; private set; }

		[field: SerializeField]
		public float MaxScale { get; private set; }

		[field: SerializeField]
		[field: Range(0f, 100f)]
		public float MinScaleDistance { get; private set; }

		[field: SerializeField]
		[field: Range(0f, 100f)]
		public float MaxScaleDistance { get; private set; }

		[field: SerializeField]
		public bool HasDynamicPosition { get; private set; }

		public float VisibleDistanceSqr { get; private set; }

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
		}
	}
}
