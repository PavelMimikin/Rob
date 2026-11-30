using System;
using Core.Updater;
using Game.UI;

namespace UI
{
	public class ClickableItemsInputUpdater<T> : IUpdater
	{
		private readonly ClickableItemsModel<T> _model;

		private readonly Action<T> _onClickAction;

		public ClickableItemsInputUpdater(ClickableItemsModel<T> model, Action<T> onClickAction)
		{
		}

		public void Update()
		{
		}
	}
}
