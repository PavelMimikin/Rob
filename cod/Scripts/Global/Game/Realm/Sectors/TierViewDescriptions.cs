using ColorTheme;
using Content.ContentWrappers;
using Core;
using Kefir.InspectorAttributes;
using Models.References.Realm;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace Game.Realm.Sectors
{
	public class TierViewDescriptions : ViewDescriptions<TierDescription, TierViewDescription>
	{
		[Header("НАСТРОЙКИ ЦВЕТА")]
		[Header("Цвета ячейки")]
		[SerializeField]
		[TooltipIcon("Цвет ячейки по-умолчанию", null)]
		private PaletteColor _defaultCellColor;

		[SerializeField]
		[TooltipIcon("Цвет ячейки здания", null)]
		private PaletteColor _buildingCellColor;

		[SerializeField]
		[TooltipIcon("Цвет купленной ячейки", null)]
		private PaletteColor _ownedCellColor;

		[SerializeField]
		[TooltipIcon("Цвет купленной игроком ячейки", null)]
		private PaletteColor _playerOwnedCellColor;

		[SerializeField]
		[TooltipIcon("Цвет ячейки центрального сектора, если в секторе кто-то проживает", null)]
		private PaletteColor _sectorCenterCellColor;

		[SerializeField]
		[TooltipIcon("Цвет ячейки локации", null)]
		private PaletteColor _locationCellColor;

		[SerializeField]
		[TooltipIcon("Цвет ячейки локации при наведении", null)]
		private PaletteColor _hoverLocationCellColor;

		[SerializeField]
		[TooltipIcon("Цвет горящей ячейки", null)]
		private PaletteColor _burningCellColor;

		[SerializeField]
		[TooltipIcon("Цвет сгоревшей ячейки", null)]
		private PaletteColor _burnedCellColor;

		[Header("Цвета аутлайна")]
		[SerializeField]
		[TooltipIcon("Цвет аутлайна по-умолчанию", null)]
		private PaletteColor _defaultOutlineColor;

		[SerializeField]
		[TooltipIcon("Цвет аутлайна с владельцем", null)]
		private PaletteColor _ownedOutlineColor;

		[SerializeField]
		[TooltipIcon("Цвет аутлайна центрального сектора", null)]
		private PaletteColor _sectorCenterOutlineColor;

		[SerializeField]
		[TooltipIcon("Цвет аутлайна при наведении", null)]
		private PaletteColor _hoverOutlineColor;

		[SerializeField]
		[TooltipIcon("Цвет аутлайна при наведении камерой", null)]
		private PaletteColor _cameraHoverOutlineColor;

		[SerializeField]
		[TooltipIcon("Цвет выделенного аутлайна", null)]
		private PaletteColor _selectedOutlineColor;

		[SerializeField]
		[TooltipIcon("Цвет аутлайна при наведении на здание", null)]
		private PaletteColor _hoverBuildingOutlineColor;

		[SerializeField]
		[TooltipIcon("Цвет выделенного аутлайна здания", null)]
		private PaletteColor _selectedBuildingOutlineColor;

		[SerializeField]
		[TooltipIcon("Цвет аутлайна горящих секторов", null)]
		private PaletteColor _burnOutlineColor;

		[Header("Цвета ребер")]
		[SerializeField]
		[TooltipIcon("Цвет ребер по-умолчанию", null)]
		private PaletteColor _defaultEdgesColor;

		[Space]
		[Header("Ячейка")]
		[SerializeField]
		[TooltipIcon("Материал маркера обычного поселенца внутри ячейки", null)]
		private AssetReference _defaultPopulationMaterial;

		[SerializeField]
		[TooltipIcon("Материал маркера игрока внутри ячейки", null)]
		private AssetReference _selfPopulationMaterial;

		[field: Space]
		[field: Header("НАСТРОЙКИ ПРИ ОТДАЛЕНИИ КАМЕРЫ\nИспользует нормализованные значения [0, 1], где 1 - максимальное отдоление")]
		[field: Header("Аутлайн")]
		[field: SerializeField]
		[field: TooltipIcon("Толщина обводки", null)]
		public AnimationCurve OutlineSize { get; private set; }

		[field: SerializeField]
		[field: TooltipIcon("Толщина обводки горящей зоны", null)]
		public AnimationCurve BurnOutlineSize { get; private set; }

		[field: Space]
		[field: Header("Ячейка")]
		[field: SerializeField]
		[field: TooltipIcon("Прозрачность цвета", null)]
		public AnimationCurve CellColorAlphaMultiplier { get; private set; }

		[field: SerializeField]
		[field: TooltipIcon("Толщина ребер", null)]
		public AnimationCurve EdgeSize { get; private set; }

		[field: SerializeField]
		[field: TooltipIcon("Прозрачность цвета", null)]
		public AnimationCurve DetailAlphaAnimation { get; private set; }

		public NotInstantiateLoadedContent<Material> DefaultPopulationMaterial { get; private set; }

		public NotInstantiateLoadedContent<Material> SelfPopulationMaterial { get; private set; }

		public Color DefaultCellColor
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(Color);
			}
		}

		public Color BuildingCellColor
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(Color);
			}
		}

		public Color OwnedCellColor
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(Color);
			}
		}

		public Color PlayerOwnedCellColor
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(Color);
			}
		}

		public Color LocationCellColor
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(Color);
			}
		}

		public Color SectorCenterCellColor
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(Color);
			}
		}

		public Color HoverLocationCellColor
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(Color);
			}
		}

		public Color BurningCellColor
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(Color);
			}
		}

		public Color BurnedCellColor
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(Color);
			}
		}

		public Color DefaultOutlineColor
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(Color);
			}
		}

		public Color OwnedOutlineColor
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(Color);
			}
		}

		public Color SectorCenterOutlineColor
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(Color);
			}
		}

		public Color HoverOutlineColor
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(Color);
			}
		}

		public Color CameraHoverOutlineColor
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(Color);
			}
		}

		public Color SelectedOutlineColor
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(Color);
			}
		}

		public Color HoverBuildingOutlineColor
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(Color);
			}
		}

		public Color SelectedBuildingOutlineColor
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(Color);
			}
		}

		public Color BurnOutlineColor
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(Color);
			}
		}

		public Color DefaultEdgesColor
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(Color);
			}
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private void OnChanged()
		{
		}

		protected override void AfterDeserialize()
		{
		}
	}
}
