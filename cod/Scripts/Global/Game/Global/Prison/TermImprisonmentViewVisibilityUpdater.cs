using Core.Updater;
using Game.Global.Checkers;
using Game.Shared.Models.Screens;

namespace Game.Global.Prison
{
	public class TermImprisonmentViewVisibilityUpdater : IUpdater
	{
		private readonly TermImprisonmentView _view;

		private readonly ScreenOpenChecker _filter;

		private readonly bool _visibleWhenOpen;

		public TermImprisonmentViewVisibilityUpdater(TermImprisonmentView view, IScreenModel[] screens, bool visibleWhenOpen)
		{
		}

		public void Update()
		{
		}
	}
}
