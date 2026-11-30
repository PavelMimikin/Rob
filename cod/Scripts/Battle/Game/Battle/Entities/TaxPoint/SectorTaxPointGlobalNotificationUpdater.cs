using Core.Updater;
using Framework.Core.Now;
using Game.Global;
using Game.Global.Clan.Model;
using UnityEngine.Localization;

namespace Game.Battle.Entities.TaxPoint
{
	public class SectorTaxPointGlobalNotificationUpdater : IUpdater
	{
		private readonly GlobalModel _globalModel;

		private readonly INow _now;

		private readonly LocalizedString _takeConquestSettlementTaxReady;

		private readonly ClanModel _clanModel;

		private bool? _isReady;

		public SectorTaxPointGlobalNotificationUpdater(GlobalModel globalModel, LocalizationKeys localizationKeys)
		{
		}

		public void Update()
		{
		}

		private long GetTimeLeft()
		{
			return 0L;
		}
	}
}
