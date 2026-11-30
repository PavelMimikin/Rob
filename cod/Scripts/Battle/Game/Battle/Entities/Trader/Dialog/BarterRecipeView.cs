using System.Collections.Generic;
using Game.Battle.Inventory;
using Game.Global;
using UI;
using UnityEngine;
using UnityEngine.Localization.Components;
using Utils.UiState;

namespace Game.Battle.Entities.Trader.Dialog
{
	public class BarterRecipeView : MonoBehaviour
	{
		private enum Recipe
		{
			Incomplete = 0,
			Done = 1
		}

		[SerializeField]
		[EnumInfo(typeof(TransitionType))]
		private EnumStateElement<TransitionType> _selectedState;

		[SerializeField]
		[EnumInfo(typeof(Recipe))]
		private EnumStateElement<Recipe> _recipeState;

		[SerializeField]
		private Animation _barterDoneAnimation;

		[field: SerializeField]
		public List<BarterItemView> BarterItemViews { get; private set; }

		[field: SerializeField]
		public InventoryCellsItemView RewardItemView { get; private set; }

		[field: SerializeField]
		public LocalizeStringEvent BarterRecipeTitle { get; private set; }

		[field: SerializeField]
		public CompositeButtonView Button { get; private set; }

		public void SetSelected(bool isSelected)
		{
		}

		public void SetRecipeComplete(bool isComplete)
		{
		}

		public void PlayDoneAnimation()
		{
		}
	}
}
