using System;
using Core.Updater;

namespace UI
{
	public class TouchPointerActionUpdater : IUpdater
	{
		private readonly Action _clickAction;

		private readonly PointerButtonView _pointerButtonView;

		public TouchPointerActionUpdater(Action clickAction, PointerButtonView pointerButtonView)
		{
		}

		public void Update()
		{
		}
	}
}
