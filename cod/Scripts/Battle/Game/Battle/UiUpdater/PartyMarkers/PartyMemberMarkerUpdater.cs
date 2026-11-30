using Core;
using Core.Updater;
using Game.Battle.Map;
using Game.Global.Party;
using Models.References.Party;

namespace Game.Battle.UiUpdater.PartyMarkers
{
	public class PartyMemberMarkerUpdater : IUpdater
	{
		private readonly PartyMemberSlotDescription _partyMemberSlotDescription;

		private readonly MapMarkersModel _mapMarkersModel;

		private readonly PartyModel _partyModel;

		private readonly PartyMemberModel _partyMember;

		private IMapMarkerModel _mapMarkerModel;

		private bool _isKnockout;

		private bool _isArrest;

		private bool _isHandsUp;

		private bool _isActive;

		private bool _isInVehicle;

		public PartyMemberMarkerUpdater(PartyMemberSlotDescription partyMemberSlotDescription, PartyModel partyModel, MapMarkersModel mapMarkersModel, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		private void SetDefault()
		{
		}

		private void RemoveMarker()
		{
		}
	}
}
