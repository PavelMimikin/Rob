using System;
using System.Collections.Generic;
using Core.Pool;
using Core.Updater;

namespace Game.Global
{
	public class ChosenClickUpdater<TTab> : UpdaterPoolItem, IUpdater
	{
		private readonly EqualityComparer<TTab> _comparer;

		private readonly List<IUpdater> _updaters;

		private TabData<TTab> _currentTab;

		private List<ChosenTabView<TTab>> _tabsViews;

		private Action _playSoundAction;

		private TTab _lastValue;

		public ChosenClickUpdater<TTab> Init(TabData<TTab> currentTab, List<ChosenTabView<TTab>> tabsViews, Action playSoundAction)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		protected override void OnUpdate()
		{
		}

		private void SetTabActive()
		{
		}

		void IUpdater.Update()
		{
		}
	}
}
