using Core.Updater;
using Game.Global;

namespace Game.Battle.Laptop.ShopBuy
{
	public class LaptopScrollResetUpdater : IUpdater
	{
		private readonly TabData<int> _currentFilter;

		private readonly TabData<int> _currentSubFilter;

		private readonly TraderShowcaseView _showcaseView;

		private int _filter;

		private int _subFilter;

		public LaptopScrollResetUpdater(TabData<int> currentFilter, TabData<int> currentSubFilter, TraderShowcaseView showcaseView)
		{
		}

		public void Update()
		{
		}
	}
}
