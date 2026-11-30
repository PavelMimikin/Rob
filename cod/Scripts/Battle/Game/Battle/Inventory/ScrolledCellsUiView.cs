using System.Collections.Generic;
using Game.Battle.Inventory.Progress;
using Game.Battle.Inventory.Slot;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.UI;

namespace Game.Battle.Inventory
{
	public class ScrolledCellsUiView : MonoBehaviour
	{
		[Tooltip("Зона видимости слотов, для эффекта должна быть меньше, чем ViewPort у ScrollRect, если Rect слота не попадает в эту зону, то при его наполнении происходит прокрутка элемента до зоны видимости")]
		[SerializeField]
		private RectTransform _scrollToSlotViewport;

		[SerializeField]
		private RectTransform _unlocked;

		[SerializeField]
		private RectTransform _takeOnly;

		[SerializeField]
		private RectTransform _locked;

		[SerializeField]
		private GameObject _tierHeadersParent;

		private RectTransform _scrollRect;

		[field: SerializeField]
		public ScrollRect ScrollRect { get; private set; }

		[field: SerializeField]
		public List<TraderCategoryHeaderView> TraderTierHeaderViews { get; private set; }

		[field: SerializeField]
		public List<RectTransform> TraderTierGrids { get; private set; }

		[field: SerializeField]
		public Transform ItemParent { get; private set; }

		[field: SerializeField]
		public Transform FrameParent { get; private set; }

		[field: SerializeField]
		public Transform RevealParent { get; private set; }

		[field: SerializeField]
		public float CellSize { get; private set; }

		[field: SerializeField]
		public Vector2 CellPadding { get; private set; }

		[field: SerializeField]
		public float TierVerticalPadding { get; private set; }

		[field: SerializeField]
		public float TierHeaderVerticalPadding { get; private set; }

		[field: SerializeField]
		public DropAreaView DropAreaView { get; private set; }

		[field: SerializeField]
		public DragShadowView DragShadowView { get; private set; }

		[field: SerializeField]
		public InventoryProgressView InventoryProgressView { get; private set; }

		[field: SerializeField]
		public RectTransform AreaTransform { get; private set; }

		public RectTransform ScrollToSlotViewport
		{
			get
			{
				return null;
			}
		}

		public Vector2 ContentRect { get; private set; }

		private RectTransform GetScrollRect
		{
			get
			{
				return null;
			}
		}

		public void ShowLines(bool show)
		{
		}

		public void SetActiveTiersView(bool active)
		{
		}

		public void ActivateNextGroupGrid(int groupIndex, int startLine, int lineCount)
		{
		}

		public void ActivateNextGroupHeader(int groupIndex, int startLine, LocalizedString title, bool locked)
		{
		}

		public void SetLinesCount(int unlockedValue, int takeOnlyValue)
		{
		}

		public void SetAreaSizeShowLinesWithCategory(int showLines, int categoryInex)
		{
		}

		public void ResetScrollRect()
		{
		}

		private void ForceRebindToScrollbar(bool enableScrollbarAfter)
		{
		}

		private int GetMaxVisibleLines()
		{
			return 0;
		}
	}
}
