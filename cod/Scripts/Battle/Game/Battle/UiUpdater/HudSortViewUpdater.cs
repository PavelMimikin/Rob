using System;
using Core.Updater;

namespace Game.Battle.UiUpdater
{
	public class HudSortViewUpdater : IUpdater
	{
		private readonly HudSortedViewsModel _hudSortedViewsModel;

		private readonly Comparison<SortedView> _comparison;

		public HudSortViewUpdater(HudSortedViewsModel hudSortedViewsModel)
		{
		}

		public void Update()
		{
		}

		private static int Compare(SortedView x, SortedView y)
		{
			return 0;
		}
	}
}
