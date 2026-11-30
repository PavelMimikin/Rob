using System;
using ColorTheme;
using Kefir.InspectorAttributes;
using UnityEngine;
using UnityEngine.UIElements;

namespace Game.Battle.Markers
{
	[Serializable]
	public class MarkerViewDescription : ISerializationCallbackReceiver
	{
		[SerializeField]
		[HideInInspector]
		private string _name;

		[field: SerializeField]
		[field: FilterEnumField]
		public Marker Marker { get; private set; }

		[field: TooltipIcon("Паттерн (форма) размещения маркера на HUDe.", null)]
		[field: SerializeField]
		public MarkerPlacementPattern PlacementPattern { get; private set; }

		[field: TooltipIcon("Способ расчета позиции маркера на HUDe.\nViewport - расчет между экранными позициями объекта и центром экрана.\nWorld - расчет между мировыми координатами игрока и объекта.", null)]
		[field: SerializeField]
		public MarkerPlacementBehaviour PlacementBehaviour { get; private set; }

		[field: Space]
		[field: SerializeField]
		public Sprite Sprite { get; private set; }

		[field: SerializeField]
		public PaletteColor Color { get; private set; }

		[field: SerializeField]
		public float IconScale { get; private set; }

		[field: SerializeField]
		[field: TooltipIcon("Отображать у маркера задний фон", null)]
		public bool IsBackground { get; private set; }

		[field: SerializeField]
		public PaletteColor BackgroundColor { get; private set; }

		[field: SerializeField]
		public float BackgroundScale { get; private set; }

		[field: SerializeField]
		public bool AlwaysShowArrow { get; private set; }

		[field: TooltipIcon("Всегда рисовать маркер на паттерне размещения.\nНапример, всегда рисовать маркер на окружности, даже если объект сейчас внутри.", null)]
		[field: SerializeField]
		public bool AlwaysOnPlacementPattern { get; private set; }

		[field: SerializeField]
		public bool VisibleInScreen { get; private set; }

		[field: SerializeField]
		public bool VisibleOutScreen { get; private set; }

		[field: TooltipIcon("Дополнительная коррекция положения перекрывающихся маркеров..", null)]
		[field: SerializeField]
		public bool IsResolveCollisions { get; private set; }

		[field: TooltipIcon("Маркер виден НЕ БЛИЖЕ указанной дистанции.", null)]
		[field: SerializeField]
		public float MinVisibleDistance { get; private set; }

		[field: TooltipIcon("Маркер виден НЕ ДАЛЬШЕ указанной дистанции", null)]
		[field: SerializeField]
		public float MaxVisibleDistance { get; private set; }

		[field: Space]
		[field: SerializeField]
		public bool ShowDistance { get; private set; }

		[field: SerializeField]
		public bool ShowDistanceOutScreen { get; private set; }

		[field: SerializeField]
		public bool PlayAnimationOnAppearance { get; private set; }

		[field: SerializeField]
		public PaletteColor AppearanceAnimationBackgroundColor { get; private set; }

		[field: SerializeField]
		public float FirstLookMarkerMinShowTimeInSeconds { get; private set; }

		public bool HasCustomIcon
		{
			get
			{
				return false;
			}
		}

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
		}
	}
}
