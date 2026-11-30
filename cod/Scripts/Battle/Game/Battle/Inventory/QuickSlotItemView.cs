using Game.Battle.Inventory.Slot;
using Game.Global.UI;
using UI;
using UnityEngine;
using UnityEngine.UI;
using Utils.UiState;

namespace Game.Battle.Inventory
{
	public class QuickSlotItemView : MonoBehaviour, IItemDurabilityView, IItemSelectedView, ISlotIconView
	{
		private enum SelectedStates
		{
			None = 0,
			Selected = 1,
			SelectedBroken = 2
		}

		private const int _unbrokenState = 0;

		private const int _brokenState = 1;

		[SerializeField]
		private InventoryItemDurabilityView _brokenView;

		[SerializeField]
		private StateGroup _state;

		[SerializeField]
		private Image _progress;

		[SerializeField]
		private RectTransform _progressRectTransform;

		[SerializeField]
		private StateElementBase _selectedState;

		[SerializeField]
		private ImageExtend _emptyIcon;

		[SerializeField]
		private ImageExtend _lockIcon;

		private bool? _lockEnabled;

		private bool? _emptyEnabled;

		private bool _isBroken;

		[field: SerializeField]
		public InventoryItemRareView InventoryItemRareView { get; private set; }

		[field: SerializeField]
		public InventoryIconView InventorySlotView { get; private set; }

		public bool IsSelected { get; private set; }

		private void Awake()
		{
		}

		public void SetProgress(float progress)
		{
		}

		public void SetBroken(bool value)
		{
		}

		public void SetSelected(bool value)
		{
		}

		private void UpdateColor()
		{
		}

		public void SetIcon()
		{
		}

		public void SetEmpty()
		{
		}

		public void SetLock()
		{
		}

		private void UpdateIcons(bool lockEnabled, bool emptyEnabled)
		{
		}
	}
}
