using System;
using Core.Updater;

namespace UI
{
	public class ClickButtonActionUpdater : IUpdater
	{
		private readonly Action _clickAction;

		private readonly ClickButtonView _clickButtonView;

		public ClickButtonActionUpdater(Action clickAction, ClickButtonView clickButtonView)
		{
		}

		public ClickButtonActionUpdater(Action clickAction, CompositeButtonView compositeButtonView)
		{
		}

		public void Update()
		{
		}
	}
}
