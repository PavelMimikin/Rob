using System;
using System.Collections.Generic;
using Core.Updater;

namespace Game.Global
{
	[Obsolete("Переходим на ChosenClickUpdater и ChosenTabView")]
	public class TabsClickUpdater<TTab> : IUpdater
	{
		private readonly TabData<TTab> _currentTab;

		private readonly List<TabView<TTab>> _tabsViews;

		private readonly Action _playSoundAction;

		private readonly IUpdater _updater;

		private readonly EqualityComparer<TTab> _comparer;

		private TTab _lastValue;

		public TabsClickUpdater(TabData<TTab> currentTab, List<TabView<TTab>> tabsViews, Action playSoundAction)
		{
		}

		public void Update()
		{
		}

		private void SetTabActive()
		{
		}
	}
}
