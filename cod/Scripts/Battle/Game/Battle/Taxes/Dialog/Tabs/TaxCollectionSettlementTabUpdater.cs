using Core.Updater;
using Game.Battle.Taxes.Settlement;
using Game.Global;
using Game.Global.Settings;
using Models.Models.SettlementCash;
using Models.References.Realm;
using UI;
using UnityEngine.Localization;

namespace Game.Battle.Taxes.Dialog.Tabs
{
	public class TaxCollectionSettlementTabUpdater : IUpdater
	{
		private readonly TaxCollectionDialogModel _taxDialogModel;

		private readonly TaxCollectionSettlementModel _taxSettlementModel;

		private readonly SettlementCashModel _settlementCashModel;

		private readonly TaxCollectionDialogView _taxDialogView;

		private readonly GameSettingsModel _gameSettingsModel;

		private readonly string _hiddenInfo;

		private long _lastMoneyAmount;

		public TaxCollectionSettlementTabUpdater(SettlementCashModel settlementCashModel, TaxCollectionDialogModel taxDialogModel, TaxCollectionDialogView taxDialogView, LocalizedString buttonText, SectorDescription sectorDescription, GlobalModel globalModel, Text hiddenInfoLabel)
		{
		}

		public void Update()
		{
		}

		private void UpdateOwner()
		{
		}

		private void UpdateTaxes()
		{
		}

		private void UpdateTip()
		{
		}

		private void UpdateTakeButton()
		{
		}
	}
}
