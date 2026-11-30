using Core.Updater;
using Game.Global;
using Models.Models.RegionUserSettlement;
using Utils.UiState;

namespace Game.Realm.Map
{
	public class RealmHasHomeStateUpdater : IUpdater
	{
		private readonly RegionUserSettlementModel _settlementModel;

		private readonly StateGroup _hasHomeState;

		private int _lastState;

		public RealmHasHomeStateUpdater(GlobalModel globalModel, RealmUiView uiView)
		{
		}

		public void Update()
		{
		}
	}
}
