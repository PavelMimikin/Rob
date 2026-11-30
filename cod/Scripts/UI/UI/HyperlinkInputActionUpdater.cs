using System;
using Core.Updater;

namespace UI
{
	public class HyperlinkInputActionUpdater : IUpdater
	{
		private readonly TextHyperlinkView _view;

		private readonly Action<string> _action;

		public HyperlinkInputActionUpdater(TextHyperlinkView view, Action<string> action)
		{
		}

		public void Update()
		{
		}
	}
}
