using System;
using Core.Updater;

namespace UI
{
	public class ScrollWheelActionUpdater : IUpdater
	{
		private readonly Action<int> _scrollAction;

		private readonly ScrollWheelView _scrollWheelView;

		public ScrollWheelActionUpdater(Action<int> scrollAction, ScrollWheelView scrollWheelView)
		{
		}

		public void Update()
		{
		}
	}
}
