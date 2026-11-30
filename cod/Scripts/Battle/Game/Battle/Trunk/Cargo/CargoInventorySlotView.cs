using Game.Battle.Inventory.Slot;
using Game.Global.UI;
using Models.References.Inventory;
using UI;
using UnityEngine;
using UnityEngine.UI;
using Utils.UiState;

namespace Game.Battle.Trunk.Cargo
{
	public class CargoInventorySlotView : MonoBehaviour
	{
		public enum CargoSlotState
		{
			Unavailable = 0,
			Empty = 1,
			Occupied = 2,
			Hidden = 3
		}

		[SerializeField]
		private StateElementBase _slotState;

		[SerializeField]
		private Image _image;

		[SerializeField]
		private LineAndBackgroundRareView _rareView;

		[SerializeField]
		private InventoryItemCumulativeView _cumulativeView;

		[field: SerializeField]
		public ClickButtonView ButtonTake { get; private set; }

		[field: SerializeField]
		public PointerButtonView PointerButtonView { get; private set; }

		[field: SerializeField]
		public RectTransform RectTransform { get; private set; }

		public void SetRarity(RarityItem rarity)
		{
		}

		public void SetImage(Sprite sprite)
		{
		}

		public void SetIsCumulative(bool isCumulative)
		{
		}

		public void SetCumulativeProgress(int current, int max)
		{
		}

		public void SetState(CargoSlotState state)
		{
		}
	}
}
