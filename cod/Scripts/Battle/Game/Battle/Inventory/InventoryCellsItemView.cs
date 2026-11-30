using Game.Battle.Inventory.Slot;
using Game.Global.UI;
using UI;
using UnityEngine;

namespace Game.Battle.Inventory
{
	public class InventoryCellsItemView : MonoBehaviour, IItemCompositeView, IItemDurabilityView
	{
		[SerializeField]
		private RectTransform _transform;

		[SerializeField]
		private RectTransform _compositeTransform;

		[field: SerializeField]
		public SlotBlockedView SlotBlockedView { get; private set; }

		[field: Tooltip("Блокировка с замочком, на случай если не выучен навык покупки предметов")]
		[field: SerializeField]
		public SlotLockedView SlotLockedView { get; private set; }

		[field: SerializeField]
		public InventoryIconView InventorySlotView { get; private set; }

		[field: SerializeField]
		public LineAndBackgroundRareView RareView { get; private set; }

		[field: SerializeField]
		public DraggableItemView DraggableItemView { get; private set; }

		[field: SerializeField]
		public PointerButtonView PointerButtonView { get; private set; }

		[field: SerializeField]
		public NewContentIndicatorView NewContentIndicatorView { get; private set; }

		public RectTransform BackgroundParent
		{
			get
			{
				return null;
			}
		}

		public RectTransform CompositeParent
		{
			get
			{
				return null;
			}
		}

		public void SetSize(Vector2 size)
		{
		}

		public void SetPosition(Vector2 position)
		{
		}

		public void ResetView()
		{
		}

		public void SetBroken(bool value)
		{
		}
	}
}
