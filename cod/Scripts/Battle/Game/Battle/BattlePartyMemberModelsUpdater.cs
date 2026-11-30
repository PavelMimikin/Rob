using ClientCore.CharacterSlotsModel;
using Core;
using Core.Updater;
using Game.Global.Party;
using Models.Data.Party;
using Models.Models.PlayerBattle;

namespace Game.Battle
{
	public class BattlePartyMemberModelsUpdater : IUpdater
	{
		private readonly PartyModel _partyModel;

		private readonly BattlePartyMembersData _partyMembersData;

		private readonly PartyVehiclesData _partyVehiclesData;

		private readonly ClientCharacterSlotsModel _characterSlotsModel;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly VehicleOwnersModel _vehicleOwnersModel;

		private readonly PlayerBattleModel _playerBattleModel;

		public BattlePartyMemberModelsUpdater(PartyModel partyModel, BattlePartyMembersData partyMembersData, PartyVehiclesData partyVehiclesData, BattleModel battleModel, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		private void ClearAllMembersInfo()
		{
		}

		private void UpdateCharacterPosition(PartyMemberModel partyMemberModel, int entityId)
		{
		}

		private void UpdateVehiclePosition(PartyMemberModel partyMemberModel)
		{
		}
	}
}
