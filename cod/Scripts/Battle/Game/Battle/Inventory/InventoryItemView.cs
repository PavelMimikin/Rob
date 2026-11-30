using ColorTheme;
using Game.Battle.Inventory.Slot;
using Game.Global.UI;
using UI;
using UnityEngine;

namespace Game.Battle.Inventory
{
	public class InventoryItemView : MonoBehaviour, IItemCompositeView, IItemDurabilityView
	{
		[SerializeField]
		private GraphicsPalette _backgroundPalette;

		[SerializeField]
		private ColorStyleViewDescription _colorStyle;

		[field: SerializeField]
		public DraggableItemView DraggableItemView { get; private set; }

		[field: SerializeField]
		public PointerButtonView PointerButtonView { get; private set; }

		[field: SerializeField]
		public InventorySlotGlowView InventorySlotGlowView { get; private set; }

		[field: SerializeField]
		public SlotBlockedView SlotBlockedView { get; private set; }

		[field: Tooltip("Блокировка с замочком")]
		[field: SerializeField]
		public SlotLockedView SlotLockedView { get; private set; }

		[field: SerializeField]
		public InventoryIconView InventorySlotView { get; private set; }

		[field: SerializeField]
		public LineAndBackgroundRareView RareView { get; private set; }

		[field: SerializeField]
		public EquipSlotView EquipSlotView { get; private set; }

		[field: SerializeField]
		public PointerMoveView PointerMoveView { get; private set; }

		[field: SerializeField]
		public RectTransform BackgroundParent { get; private set; }

		[field: SerializeField]
		public RectTransform CompositeParent { get; private set; }

		[field: SerializeField]
		public InventoryItemDelayLockView DelayLockView { get; private set; }

		public void ResetView()
		{
		}

		public void SetBroken(bool value)
		{
		}
	}
}
