using Core.Updater;
using Game.Global.Party;

namespace Game.Global.Logs
{
	public class PartyLogUpdater : IUpdater
	{
		private const string _sentryPartySizeKey = "game.party.size";

		private readonly PartyModel _partyModel;

		private int _partySize;

		private bool _hasParty;

		public PartyLogUpdater(PartyModel partyModel)
		{
		}

		public void Update()
		{
		}

		private void SetSentryData(int partySize)
		{
		}

		private void ClearSentryData()
		{
		}
	}
}
