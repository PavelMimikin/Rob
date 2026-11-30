using Core;
using Core.Updater;
using Game.Battle.EntityModel.Player;
using Game.Battle.Map;
using Game.Global.Party;

namespace Game.Battle.UiUpdater
{
	public class PlayerMarkerViewUpdater : IUpdater
	{
		private readonly PlayerClientModel _clientModel;

		private readonly PartyModel _partyModel;

		private readonly MapMarkersModel _mapMarkersModel;

		private bool _hasParty;

		private IMapMarkerModel _mapMarkerModel;

		public PlayerMarkerViewUpdater(PlayerClientModel clientModel, PartyModel partyModel, MapMarkersModel mapMarkersModel, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		private bool HasParty()
		{
			return false;
		}

		private void AddPlayerMarker(bool hasParty)
		{
		}

		private void Dispose()
		{
		}
	}
}
