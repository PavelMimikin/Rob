using Core.Updater;
using Game.Battle.Taxes.Clan;
using Game.Global;
using Game.Global.Clan;
using Game.Global.Clan.Model;
using UnityEngine.Localization;

namespace Game.Battle.Taxes.Dialog.Tabs
{
	public class TaxCollectionClanTabUpdater : IUpdater
	{
		private readonly ClanModel _clanModel;

		private readonly TaxCollectionDialogModel _taxDialogModel;

		private readonly TaxCollectionClanModel _taxClanModel;

		private readonly TaxCollectionDialogView _taxDialogView;

		private readonly ClanEmblemViewDescriptions _clanEmblemDescriptions;

		private long _lastMoneyAmount;

		public TaxCollectionClanTabUpdater(GlobalModel globalModel, TaxCollectionDialogModel taxDialogModel, TaxCollectionDialogView taxDialogView, LocalizedString buttonText, ClanEmblemViewDescriptions clanEmblemDescriptions)
		{
		}

		public void Update()
		{
		}

		private void UpdateClan()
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
