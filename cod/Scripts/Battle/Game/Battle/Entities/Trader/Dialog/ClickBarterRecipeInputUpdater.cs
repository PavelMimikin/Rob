using System;
using System.Collections.Generic;
using Core.Updater;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.Battle.Entities.Trader.Dialog
{
	public class ClickBarterRecipeInputUpdater : IUpdater
	{
		private readonly InputActions _inputActions;

		private readonly Action<int> _onClickAction;

		private readonly List<RectTransform> _rectTransforms;

		private readonly RectTransform _viewport;

		private readonly InputAction _selectionAction;

		public ClickBarterRecipeInputUpdater(InputAction selectionAction, InputActions inputActions, Action<int> onClickAction, List<RectTransform> rectTransforms, RectTransform viewport)
		{
		}

		public void Update()
		{
		}
	}
}
