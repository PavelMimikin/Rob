using Core.Updater;
using Framework.Replication.Data.Primitive;
using Game.Battle.Taxes.Clan;
using Game.Battle.Taxes.Settlement;
using Game.Global;

namespace Game.Battle.Taxes.Dialog.Tabs
{
	public class TaxCollectionTabNotificationUpdater : IUpdater
	{
		private readonly TaxCollectionSettlementModel _taxSettlementModel;

		private readonly TaxCollectionClanModel _taxClanModel;

		private readonly TaxCollectionDialogModel _taxCollectionModel;

		private readonly TaxCollectionDialogView _taxCollectionDialog;

		private readonly IPrimitiveData<long> _taxSettlementCooldownEndTs;

		private readonly IPrimitiveData<long> _taxClanCooldownEndTs;

		private bool _canPlayerTake;

		private TaxType? _lastTab;

		public TaxCollectionTabNotificationUpdater(TaxCollectionDialogModel taxCollectionModel, TaxCollectionDialogView taxCollectionDialog, GlobalModel globalModel)
		{
		}

		public void Update()
		{
		}

		private void UpdateTaxCollectionPrefsData()
		{
		}

		private bool CanPlayerTakeInCurrentTab(TaxType lastTab)
		{
			return false;
		}

		private void SetSettlementNotification()
		{
		}

		private bool CanPlayerTakeSettlementTax()
		{
			return false;
		}

		private void SetClanNotification()
		{
		}

		private bool CanPlayerTakeClanTax()
		{
			return false;
		}
	}
}
