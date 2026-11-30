using ColorTheme;
using Core.Updater;
using Game.Battle.DirtyCash;
using UI;

namespace Game.Battle.ShopSplit
{
	public class TraderSplitDescriptionTextUpdater : IUpdater
	{
		private readonly Text<int, Money, bool> _description;

		private readonly Text<Money, string> _buttonBuy;

		private readonly ShopSplitModel _shopSplitModel;

		private readonly DirtyCashModel _laptopDirtyCashModel;

		private int _currentCost;

		private int _currentCount;

		private readonly string _enoughMoneyColor;

		private readonly string _notEnoughMoneyColor;

		public TraderSplitDescriptionTextUpdater(Text<Money, string> buttonBuy, ShopSplitModel shopSplitModel, DirtyCashModel laptopDirtyCashModel, PaletteColor enoughMoneyPaletteColor, PaletteColor notEnoughMoneyPaletteColor)
		{
		}

		public void Update()
		{
		}
	}
}
