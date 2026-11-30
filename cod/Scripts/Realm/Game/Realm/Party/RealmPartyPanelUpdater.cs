using Core.Updater;
using Framework.Core.Now;
using Game.Common;
using Game.Global;
using Game.Global.Party;

namespace Game.Realm.Party
{
	public class RealmPartyPanelUpdater : IUpdater
	{
		private readonly IUpdater _updater;

		private readonly PartyMemberPanelsView _view;

		private readonly PartyModel _partyModel;

		private bool _isVisible;

		public RealmPartyPanelUpdater(PartyModel partyModel, PartyMemberPanelsView view, GlobalModel globalModel, INow now, GlobalScreenContent globalScreenContent)
		{
		}

		public void Update()
		{
		}
	}
}
