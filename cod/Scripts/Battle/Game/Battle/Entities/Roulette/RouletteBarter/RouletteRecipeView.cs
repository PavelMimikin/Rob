using Game.Battle.Inventory;
using Game.Global;
using UI;
using UnityEngine;
using UnityEngine.UI;
using Utils.UiState;

namespace Game.Battle.Entities.Roulette.RouletteBarter
{
	public class RouletteRecipeView : MonoBehaviour
	{
		private enum LockState
		{
			Unlocked = 0,
			LockedToBuy = 1,
			LockedToSell = 2
		}

		[SerializeField]
		[EnumInfo(typeof(TransitionType))]
		private EnumStateElement<TransitionType> _selectedState;

		[SerializeField]
		[EnumInfo(typeof(TransitionType))]
		private EnumStateElement<LockState> _lockedState;

		[SerializeField]
		private Animation _barterDoneAnimation;

		[field: SerializeField]
		public RouletteBarterItemView BarterItemView { get; private set; }

		[field: SerializeField]
		public InventoryCellsItemView RewardItemView { get; private set; }

		[field: SerializeField]
		public CompositeButtonView Button { get; private set; }

		[field: SerializeField]
		public HorizontalLayoutGroup LayoutGroup { get; private set; }

		public void SetSelected(bool isSelected)
		{
		}

		public void SetLocked(bool isLocked, bool isSelling)
		{
		}

		public void PlayDoneAnimation()
		{
		}
	}
}
