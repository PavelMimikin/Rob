using System;
using Core.Updater;
using Game.UI;

namespace UI
{
	public class ClickableListInputUpdater : IUpdater
	{
		private readonly ClickableListModel _model;

		private readonly Action _onClickAction;

		public ClickableListInputUpdater(ClickableListModel model, Action onClickAction)
		{
		}

		public void Update()
		{
		}
	}
}
