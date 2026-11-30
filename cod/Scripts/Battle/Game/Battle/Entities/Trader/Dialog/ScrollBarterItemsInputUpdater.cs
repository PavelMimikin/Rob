using System.Collections.Generic;
using Core.Updater;
using UI;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Battle.Entities.Trader.Dialog
{
	public class ScrollBarterItemsInputUpdater : IUpdater
	{
		private readonly InputActions _inputActions;

		private readonly RecipeScrollerModel _scrollerModel;

		private readonly List<RectTransform> _recipeRectTransforms;

		private readonly List<PointerButtonView> _views;

		private readonly ScrollRect _scrollRect;

		private readonly int _capacity;

		private float _soundScrollCooldownEndTs;

		private bool _isSoundRequested;

		public ScrollBarterItemsInputUpdater(InputActions inputActions, List<RectTransform> recipeRectTransforms, List<PointerButtonView> views, int capacity, RecipeScrollerModel scrollerModel, NoWheelScrollRect scrollRect)
		{
		}

		public void Update()
		{
		}

		private void TrySelectIndex(int newIndex)
		{
		}
	}
}
