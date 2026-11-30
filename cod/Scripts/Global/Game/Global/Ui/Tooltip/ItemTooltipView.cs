using System;
using System.Collections.Generic;
using Game.Global.Rare;
using Game.Global.TooltipHintButton;
using Models.References.Inventory;
using SharedType;
using TMPro;
using UI;
using UnityEngine;
using UnityEngine.Localization;
using Utils.UiState;

namespace Game.Global.UI.Tooltip
{
	public class ItemTooltipView : MonoBehaviour, IItemRareView
	{
		private readonly Vector3[] _corners;

		[SerializeField]
		private TextMeshProUGUI _itemName;

		[SerializeField]
		private TextMeshProUGUI _itemDescription;

		[SerializeField]
		private TextMeshProUGUI _itemType;

		[SerializeField]
		private RectTransform _transform;

		[SerializeField]
		private RareView _imageRare;

		[SerializeField]
		private RareView _decorRare;

		[SerializeField]
		private RareView _nameRare;

		[SerializeField]
		private RectTransform[] _transformsForCorners;

		[SerializeField]
		private GameObject _itemTopStatsContainer;

		[SerializeField]
		private EnumStateElement<MoneyType> _moneyState;

		[SerializeField]
		private GameObject _actionsContainer;

		[SerializeField]
		private GameObject _descriptionContainer;

		private GameObject _gameObject;

		[field: SerializeField]
		public ClickButtonView UseButton { get; private set; }

		[field: SerializeField]
		public ClickButtonView EquipButton { get; private set; }

		[field: SerializeField]
		public ClickButtonView UnequipButton { get; private set; }

		[field: SerializeField]
		public ClickButtonView SplitButton { get; private set; }

		[field: SerializeField]
		public ClickButtonView DropButton { get; private set; }

		[field: SerializeField]
		public ClickButtonView SellButton { get; private set; }

		[field: SerializeField]
		public ClickButtonView MoveButton { get; private set; }

		[field: SerializeField]
		public ClickButtonView InstallButton { get; private set; }

		[field: SerializeField]
		public ClickButtonView BuyButton { get; private set; }

		[field: SerializeField]
		public ClickButtonView UnloadButton { get; private set; }

		[field: SerializeField]
		public ClickButtonView ReloadButton { get; private set; }

		[field: SerializeField]
		public ClickButtonView FindButton { get; private set; }

		[field: SerializeField]
		public ClickButtonView CollectButton { get; private set; }

		[field: SerializeField]
		public ClickButtonView FindInVendor { get; private set; }

		[field: SerializeField]
		public ClickButtonView UseConsumableItemButton { get; private set; }

		[field: SerializeField]
		public List<ItemStatView> ItemStatViews { get; private set; }

		[field: SerializeField]
		public DamageDistanceGraphView DamageGraph { get; private set; }

		[field: SerializeField]
		public ArmorStatView ArmorStatView { get; private set; }

		[field: SerializeField]
		public TooltipCumulativeProgressView CumulativeProgressView { get; private set; }

		[field: SerializeField]
		public ItemStatView DurabilityStatView { get; private set; }

		[field: SerializeField]
		public TooltipPriceStatView CostPriceStatView { get; private set; }

		[field: SerializeField]
		public GameObject PriceHolder { get; private set; }

		[field: SerializeField]
		public GameObject[] PriceSeparators { get; private set; }

		[field: SerializeField]
		public TooltipHintButtonView TooltipHintButtonView { get; private set; }

		[field: SerializeField]
		public ItemTooltipWarningView ItemTooltipWarningView { get; private set; }

		[field: SerializeField]
		public RectChangeListener RectChangeListener { get; private set; }

		[field: SerializeField]
		public TooltipCarUpgradeView VehicleUpgradeView { get; private set; }

		[field: SerializeField]
		public TooltipFurnitureView FurnitureView { get; private set; }

		[field: SerializeField]
		public TooltipVehicleView VehicleView { get; private set; }

		private GameObject CachedGameObject
		{
			get
			{
				return null;
			}
		}

		public TextMeshProUGUI ItemName
		{
			get
			{
				return null;
			}
		}

		public void SetActive(bool isActive, bool isActionContainerActive, bool isDescriptionContainerActive)
		{
		}

		public void SetTopStatsActive(bool isActive)
		{
		}

		public Vector2 GetCurrentSize()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector2);
		}

		public ValueTuple<Vector2, Vector2> GetCorners()
		{
			return default(ValueTuple<Vector2, Vector2>);
		}

		public void SetPosition(Vector2 position)
		{
		}

		public void SetName(LocalizedString title)
		{
		}

		public void SetDescription(string description)
		{
		}

		public void SetType(string itemType)
		{
		}

		public void SetRarity(RarityItem rareItem)
		{
		}

		public void SetMonetState(MoneyType state)
		{
		}
	}
}
