using Core;
using Core.Updater;
using Game.Battle.BattleScreenContentDirectory.Localization;
using Game.Global.TooltipMini;
using Game.Global.Ui;

namespace Game.Battle.Taxes.Dialog
{
	public class TaxCollectionTooltipUpdater : IUpdater
	{
		private readonly TaxCollectionDialogView _dialogView;

		private readonly TooltipMiniModel _tooltipMiniModel;

		private readonly TaxKeys _taxKeys;

		private readonly TooltipPositionSettings _tooltipPositionSettings;

		private readonly TooltipMiniContext _toolTipContext;

		private bool _isOpenedByUs;

		public TaxCollectionTooltipUpdater(TaxCollectionDialogView dialogView, TooltipMiniModel tooltipMiniModel, TaxKeys taxKeys, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}
	}
}
