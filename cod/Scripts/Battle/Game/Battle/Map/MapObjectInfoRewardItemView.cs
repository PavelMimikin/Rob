using Game.Battle.Inventory.Slot;
using Models.References.Inventory;
using UI;
using UnityEngine;
using UnityEngine.UI;
using Utils.UiState;

namespace Game.Battle.Map
{
	public class MapObjectInfoRewardItemView : MonoBehaviour
	{
		public enum RewardSize
		{
			Narrow = 0,
			Wide = 1
		}

		[SerializeField]
		private InventoryItemRareView _inventoryItemRareView;

		[SerializeField]
		private Image _icon;

		[SerializeField]
		private StateElementBase _sizeState;

		[field: SerializeField]
		public RectTransform RectTransform { get; private set; }

		[field: SerializeField]
		public PointerButtonView PointerButtonView { get; private set; }

		public void SetData(Sprite sprite, RarityItem rarity, RewardSize rewardSize)
		{
		}
	}
}
