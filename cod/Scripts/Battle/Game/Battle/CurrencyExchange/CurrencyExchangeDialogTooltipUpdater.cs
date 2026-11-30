using Core;
using Core.Updater;
using Framework.Core.Now;
using Game.Battle.BattleScreenContentDirectory.Localization;
using Game.Battle.Inputs;
using Game.Global;
using Game.Global.TooltipMini;
using Game.Global.Ui;
using UnityEngine;

namespace Game.Battle.CurrencyExchange
{
	public class CurrencyExchangeDialogTooltipUpdater : IUpdater
	{
		private readonly InputModel _tooltipInputModel;

		private readonly TooltipMiniModel _tooltipMiniModel;

		private readonly RectTransform _tooltipTransform;

		private readonly TooltipPositionSettings _tooltipPositionSettings;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly INow _now;

		private readonly CurrencyExchangeKeys _localizationKeys;

		private bool _isOpenedByCurrentDialog;

		private int _buyRemaining;

		private int _sellRemaining;

		private TooltipMiniContext _cachedContext;

		public CurrencyExchangeDialogTooltipUpdater(GlobalModel globalModel, BattleModel battleModel, InputModel tooltipTooltipInputModel, INow now, CurrencyExchangeDialogView dialogView, BattleScreenContent battleScreenContent, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		private void Open()
		{
		}

		private void Close()
		{
		}

		private TooltipMiniContext GetContext()
		{
			return null;
		}

		private TooltipMiniContext BuildContext(int buyLimit, int buyRemaining, int sellLimit, int sellRemaining)
		{
			return null;
		}
	}
}
