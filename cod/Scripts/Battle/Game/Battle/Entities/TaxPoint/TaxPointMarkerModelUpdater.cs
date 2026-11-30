using Core.Updater;
using Framework.Core.Now;
using Game.Global.Clan.Model;
using Models.Data;
using Models.Models.PublicId;
using Models.Models.Settlement;

namespace Game.Battle.Entities.TaxPoint
{
	public class TaxPointMarkerModelUpdater : IUpdater
	{
		private readonly TaxPointMarkerModel _model;

		private readonly OwnedSettlementData _ownedSettlementData;

		private readonly SettlementModel _settlementModel;

		private readonly ClanModel _clanModel;

		private readonly PublicIdModel _publicIdModel;

		private readonly ISetNow _now;

		public TaxPointMarkerModelUpdater(TaxPointMarkerModel model, SettlementModel settlementModel, ClanModel clanModel, PublicIdModel publicIdModel, ISetNow now, OwnedSettlementData ownedSettlementData)
		{
		}

		public void Update()
		{
		}
	}
}
