using System;
using ColorTheme;
using Game.Global.UI.Map.Models;
using UI;
using UnityEngine;
using UnityEngine.UIElements;

namespace Game.Battle.Map
{
	[Serializable]
	public class MapMarkerViewDescription : ISerializationCallbackReceiver
	{
		[HideInInspector]
		public string id;

		[SerializeField]
		public PaletteColor _color;

		[SerializeField]
		[Range(0f, 100f)]
		public int priority;

		[field: SerializeField]
		[field: FilterEnumField]
		public MapMarkerType Marker { get; private set; }

		[field: SerializeField]
		public Sprite Sprite { get; private set; }

		[Tooltip("Добавляем иконку если для отображения на границе миникарты должно иметь отличный от оригинальной картинки pivot")]
		[field: SerializeField]
		public Sprite CustomOnBorderSprite { get; private set; }

		public Color Color
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(Color);
			}
		}

		[field: SerializeField]
		public float KeyboardMouseScale { get; private set; }

		[field: SerializeField]
		public float KeyboardMouseMinimapScale { get; private set; }

		[field: SerializeField]
		public float TouchScale { get; private set; }

		[field: SerializeField]
		public float TouchMinimapScale { get; private set; }

		[field: SerializeField]
		public bool CanCreateStaticMapMarker { get; private set; }

		[field: SerializeField]
		public bool CanCreateMapInfoMarker { get; private set; }

		[field: SerializeField]
		public bool IsTurning { get; private set; }

		[field: SerializeField]
		public bool IsFar { get; private set; }

		[field: SerializeField]
		public bool IsFadeAlpha { get; private set; }

		[field: SerializeField]
		public bool IsFarInRange { get; private set; }

		[field: SerializeField]
		public bool IsShowingHeightDiff { get; private set; }

		[field: SerializeField]
		public bool UsesPulsingAnimation { get; private set; }

		[field: SerializeField]
		public MapZoomLevel VisibilityLevel { get; private set; }

		[field: SerializeField]
		public Text Title { get; private set; }

		[field: SerializeField]
		public Text MapInfoDescription { get; private set; }

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
		}
	}
}
