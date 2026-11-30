using System;
using System.Collections.Generic;
using ColorTheme;
using Inputs;
using Kefir.InspectorAttributes;
using UnityEngine;

namespace Game.Battle.Map
{
	public class MapMarkerViewDescriptions : ScriptableObject, ISerializationCallbackReceiver
	{
		[SerializeField]
		private List<MapMarkerViewDescription> _markers;

		private readonly Dictionary<MapMarkerType, MapMarkerViewDescription> _dictionary;

		[SerializeField]
		private PaletteColor _clanColor;

		[TooltipIcon("Предполагаемый размер маркера по X. Исходя из него рассчитываем, чтобы не было наложения.", null)]
		[SerializeField]
		public int MarkerSizeX;

		[TooltipIcon("Предполагаемый размер маркера по Y. Исходя из него рассчитываем, чтобы не было наложения.", null)]
		[SerializeField]
		public int MarkerSizeY;

		[field: TooltipIcon("Cкейл иконки которая рисуется на границе карты(удаленные объекты)", null)]
		[field: SerializeField]
		public float KeyboardMouseIconScaleOnBorder { get; set; }

		[field: TooltipIcon("Cкейл иконки которая рисуется на границе карты(удаленные объекты)", null)]
		[field: SerializeField]
		public float TouchIconScaleOnBorder { get; set; }

		public MapMarkerViewDescription this[MapMarkerType id]
		{
			get
			{
				return null;
			}
		}

		[field: SerializeField]
		public float VisibleRange { get; private set; }

		[field: SerializeField]
		public float ShowHeightDiffRange { get; private set; }

		[field: SerializeField]
		public float HeightDiffTolerance { get; private set; }

		[field: SerializeField]
		public float MinZoomMarkersScaleMultiplier { get; private set; }

		[field: SerializeField]
		public float MaxZoomMarkersScaleMultiplier { get; private set; }

		public Color ClanColor
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(Color);
			}
		}

		[field: Header("Map selected border parameters")]
		[field: SerializeField]
		public Sprite SelectedBorderSprite { get; private set; }

		[field: SerializeField]
		public float KeyboardMouseScale { get; private set; }

		[field: SerializeField]
		public float KeyboardMouseMinimapScale { get; private set; }

		[field: SerializeField]
		public float TouchScale { get; private set; }

		[field: SerializeField]
		public float TouchMinimapScale { get; private set; }

		[field: SerializeField]
		[field: Header("Map district name parameters")]
		public float KeyboardDistrictNameScale { get; private set; }

		[field: SerializeField]
		public float KeyboardMinimapDistrictNameScale { get; private set; }

		[field: SerializeField]
		public float TouchDistrictNameScale { get; private set; }

		[field: SerializeField]
		public float TouchMinimapDistrictNameScale { get; private set; }

		[field: SerializeField]
		[field: Range(0f, 100f)]
		public int DistrictNamePriority { get; private set; }

		[field: SerializeField]
		[field: Range(0f, 1f)]
		[field: Header("Visibility parameters")]
		public float SecondZoomLevel { get; private set; }

		[field: SerializeField]
		[field: Range(0f, 1f)]
		public float ThirdZoomLevel { get; private set; }

		public ValueTuple<float, float, float> GetScales(DeviceId deviceId)
		{
			return default(ValueTuple<float, float, float>);
		}

		void ISerializationCallbackReceiver.OnBeforeSerialize()
		{
		}

		void ISerializationCallbackReceiver.OnAfterDeserialize()
		{
		}
	}
}
