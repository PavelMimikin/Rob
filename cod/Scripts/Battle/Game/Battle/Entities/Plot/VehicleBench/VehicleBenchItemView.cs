using Game.Battle.EntityModel.VehicleBench;
using Game.Battle.Inventory;
using Game.Battle.Inventory.Slot;
using Game.Global.UI;
using Models.References.Inventory;
using UI;
using UnityEngine;
using UnityEngine.UI;
using Utils.UiState;

namespace Game.Battle.Entities.Plot.VehicleBench
{
	public class VehicleBenchItemView : MonoBehaviour
	{
		[SerializeField]
		private Image _icon;

		[SerializeField]
		private LineAndBackgroundRareView _rareView;

		[SerializeField]
		private EnumStateElement<VehicleBenchDialogView.VehicleItemType> _vehicleItemType;

		[SerializeField]
		private InventorySlotGlowView _slotGlowView;

		[SerializeField]
		public DropAreaView DropAreaView;

		[field: SerializeField]
		public DraggableItemView DraggableItemView { get; private set; }

		[field: SerializeField]
		public PointerButtonView PointerButtonView { get; private set; }

		[field: SerializeField]
		public SlotBlockedView SlotBlockedView { get; private set; }

		[field: SerializeField]
		public SlotLockedView SlotLockedView { get; private set; }

		public void SetItemState(VehicleBenchDialogView.VehicleItemType state)
		{
		}

		public void SetGlow(bool isActive)
		{
		}

		public void Show(Sprite sprite, RarityItem rare)
		{
		}

		public void Hide()
		{
		}
	}
}
