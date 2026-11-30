using Game.Battle.BattleScreenContentDirectory.Localization;
using Game.Battle.EntityModel.Player;
using Game.Battle.Target;
using Game.Global.Party;
using Game.Targets;
using Models.Models.ClanBattleVehicleTeamOwner;
using Models.Models.Vehicle;
using Models.References;

namespace Game.Battle.Entities.Vehicles.Updaters
{
	public class VehicleTargetProvider : TargetProvider
	{
		private readonly VehicleModel _vehicleServerModel;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly TargetAction _enterTargetAction;

		private readonly UnityRaycastTargetOptions _options;

		private readonly PartyModel _partyModel;

		private readonly UnavailableTargetActionsKeys _unavailableKeys;

		private readonly ITargetAction _enterPoliceVehicleUnavailable;

		private readonly BattleModeDescription _battleModeDescription;

		private readonly ClanBattleTeamsCacheModel _clanBattleTeamsCacheModel;

		private readonly VehicleOwnersModel _vehicleOwnersModel;

		private readonly UnavailableTargetAction _unavailableInteractionAction;

		private bool _isHintInvisible;

		public VehicleTargetProvider(VehicleModel vehicleServerModel, IBattleEntitiesModel battleEntitiesModel, TargetAction enterTargetAction, PartyModel partyModel, UnavailableTargetActionsKeys unavailableKeys, ITargetAction enterPoliceVehicleUnavailable, BattleModeDescription battleModeDescription, ClanBattleTeamsCacheModel clanBattleTeamsCacheModel, VehicleOwnersModel vehicleOwnersModel, UnavailableTargetAction unavailableInteractionAction)
		{
		}

		protected override ITargetAction GetTargetAction()
		{
			return null;
		}

		private bool IsPlayerInsideVehicle(PlayerEntityModel player)
		{
			return false;
		}

		private bool HasAvailableSlotToEnter(PlayerEntityModel player)
		{
			return false;
		}

		private bool IsCharacterAllowedToEnterVehicle(PlayerEntityModel player)
		{
			return false;
		}

		private bool IsOwnVehicle(PlayerEntityModel player)
		{
			return false;
		}

		private bool IsPartyTeammateVehicle()
		{
			return false;
		}

		private bool IsClanBattleTeammate(ClanBattleVehicleTeamOwnerModel clanBattleTeamOwner)
		{
			return false;
		}
	}
}
