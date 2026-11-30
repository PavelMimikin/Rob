using Game.Battle.Inventory;
using Game.Battle.Inventory.Slot;
using Game.Global.UI;
using Models.References.Car.Upgrades;
using Models.References.Inventory;
using UI;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Battle.CarUpgrades
{
	public class CarUpgradeDialogSlotView : MonoBehaviour
	{
		public int SlotIndex;

		[Header("Components")]
		[SerializeField]
		private Image _icon;

		[SerializeField]
		private Image _emptyIcon;

		[SerializeField]
		private Image _glow;

		[SerializeField]
		private LineAndBackgroundRareView _rareView;

		private bool _glowEnabled;

		private Sprite _itemSprite;

		private RarityItem _itemRarity;

		private bool _isShow;

		[field: SerializeField]
		public CarUpgradeType UpgradeType { get; private set; }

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

		public void SetGlowEnable(bool enable)
		{
		}

		public void Show(Sprite sprite, RarityItem rarity)
		{
		}

		public void Hide()
		{
		}
	}
}
