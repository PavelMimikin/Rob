using Core.Updater;
using Game.Global;
using Game.Global.Chat;
using Game.Global.ImprisonmentYears;
using Game.Global.Models;
using Models.Models.RegionUserSettlement;

namespace Game.Realm
{
	public class RealmChatRestrictionUpdater : IUpdater
	{
		private readonly RegionUserModel _regionUserModel;

		private readonly RegionUserSettlementModel _settlementModel;

		private readonly IImprisonmentYearsReadonlyModel _imprisonmentYearsModel;

		private readonly ChatRestrictionModel _chatRestrictionModel;

		public RealmChatRestrictionUpdater(GlobalModel globalModel)
		{
		}

		public void Update()
		{
		}
	}
}
