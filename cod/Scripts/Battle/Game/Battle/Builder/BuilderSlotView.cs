using Game.Battle.Inventory;
using Game.Battle.Inventory.Slot;
using Game.Global.UI;
using Models.References.Inventory;
using UI;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Battle.Builder
{
	public class BuilderSlotView : MonoBehaviour
	{
		[SerializeField]
		private Image _icon;

		[SerializeField]
		private Image _emptyIcon;

		[SerializeField]
		private LineAndBackgroundRareView _rareView;

		[field: SerializeField]
		public DraggableItemView DraggableItemView { get; private set; }

		[field: SerializeField]
		public PointerButtonView PointerButtonView { get; private set; }

		[field: SerializeField]
		public DropAreaView DropAreaView { get; private set; }

		[field: SerializeField]
		public InventorySlotGlowView InventorySlotGlowView { get; private set; }

		[field: SerializeField]
		public SlotBlockedView SlotBlockedView { get; private set; }

		[field: SerializeField]
		public SlotLockedView SlotLockedView { get; private set; }

		[field: SerializeField]
		public RectTransform RectTransform { get; private set; }

		public void Show(Sprite sprite, RarityItem rare)
		{
		}

		public void Hide()
		{
		}

		public void SetEmptyIcon(Sprite sprite)
		{
		}
	}
}
