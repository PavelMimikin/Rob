using System;
using System.Collections.Generic;
using ColorTheme;
using Game.Global.UI;
using Game.Locations.BuildingDifficulty;
using UI;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;
using UnityEngine.UI;

namespace Game.Battle.Map.MapObjectInfoPanelViews
{
	public class MapObjectInfoPanelView : MonoBehaviour, ISerializationCallbackReceiver
	{
		[Serializable]
		private class Activity
		{
			[SerializeField]
			public LocationActivity LocationActivity;

			[SerializeField]
			public GameObject GameObject;
		}

		[SerializeField]
		[Space]
		private LocalizeStringEvent _title;

		[SerializeField]
		private LocalizeStringEvent _desc;

		[SerializeField]
		public TextLabel<int> TradingBonusInfoText;

		[SerializeField]
		public TextLabel<int> SpeedBonusText;

		[SerializeField]
		public TextLabel<Money> CashBonusText;

		[SerializeField]
		private ClanInfoProtectorView _protectorInfo;

		[SerializeField]
		private GameObject _profitsInfo;

		[SerializeField]
		private ScrollRect _scroll;

		[SerializeField]
		private Image _buildingIcon;

		[SerializeField]
		private List<Activity> _activities;

		[SerializeField]
		[Header("Reward")]
		private LayoutElement _rewardLayout;

		[SerializeField]
		private Vector2 _cellSize;

		[SerializeField]
		private ColorStyleViewDescription _colorStyle;

		[SerializeField]
		private PaletteColor _activeMoveBaseButtonPaletteColor;

		[SerializeField]
		private PaletteColor _inactiveMoveBaseButtonPaletteColor;

		private string _activeMoveBaseButtonColorHtml;

		private string _inactiveMoveBaseButtonColorHtml;

		private TimeSpan _oldTime;

		private readonly Dictionary<LocationActivity, GameObject> _activityDict;

		private bool? _hasError;

		[field: SerializeField]
		public ClickButtonView CloseButtonView { get; private set; }

		[field: SerializeField]
		public RectTransform RewardParent { get; private set; }

		[field: SerializeField]
		public int HorizontalCount { get; private set; }

		[field: SerializeField]
		public MapObjectInfoOwnerView OwnerInfo { get; private set; }

		public void SetInfo(LocalizedString title, LocalizedString desc)
		{
		}

		public void SetOwnerPlotActive(bool isActive)
		{
		}

		public void DiscardScrollPosition()
		{
		}

		public void SetProtectorName(string defenderTag, string defenderName)
		{
		}

		public void SetProtectorLoadingState()
		{
		}

		public void SetHideProtectorBlock()
		{
		}

		public void SetCellPosition(RectTransform cellItemView, int x, int y)
		{
		}

		public void SetRewardContainerSize(int width, int height)
		{
		}

		public void SetBuildingProfitsVisible(bool isVisible)
		{
		}

		public void SetIcon(Sprite sprite, Color color)
		{
		}

		public void SetActivityActive(LocationActivity activity)
		{
		}

		public void ClearActivities()
		{
		}

		void ISerializationCallbackReceiver.OnBeforeSerialize()
		{
		}

		void ISerializationCallbackReceiver.OnAfterDeserialize()
		{
		}
	}
}
