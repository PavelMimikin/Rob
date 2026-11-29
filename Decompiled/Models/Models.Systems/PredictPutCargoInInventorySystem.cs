using Framework.Core.Collections;
using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.CargoChargeWorkbench;
using Models.Models.CargoExchangeWorkbench;
using Models.Models.CargoInventory;
using Models.Models.CargoOpenWorkbench;
using Models.Models.CharacterCargo;
using Models.Models.CharacterSlotsModel;
using Models.Models.CharacterValidation;
using Models.Models.ClanBattleCharacterTeamModel;
using Models.Models.IPartyMemberAccessModel;
using Models.Models.Request;
using Models.Models.SettlementHelperModel;
using Models.Models.Shelving;
using Models.Models.Vehicle;
using Models.Models.WorldEntities;
using Models.References.Cargo;

namespace Models.Systems;

public class PredictPutCargoInInventorySystem : System<(int id, RequestModel<int> requestModel, CharacterCargoModel cargoModel, CharacterValidationModel validationModel)>
{
	private readonly WorldEntitiesModel _worldEntitiesModel;

	private readonly ISettlementHelperModel _settlementHelperModel;

	private readonly IPartyMemberAccessModel _partyMemberAccessModel;

	private readonly ICharacterSlotsModel _characterSlotsModel;

	private readonly IClanBattleCharacterTeamModel _clanBattleCharacterTeamModel;

	private readonly ReadOnly.Dictionary<int, VehicleModel> _vehicles;

	private readonly ReadOnly.Dictionary<int, CargoOpenWorkbenchModel> _cargoOpenWorkbenches;

	private readonly ReadOnly.Dictionary<int, CargoExchangeWorkbenchModel> _cargoExchangeWorkbenches;

	private readonly ReadOnly.Dictionary<int, ShelvingModel> _shelvings;

	private readonly ReadOnly.Dictionary<int, CargoChargeWorkbenchModel> _cargoChargeWorkbenches;

	public PredictPutCargoInInventorySystem(WorldEntitiesModel worldEntitiesModel, ISettlementHelperModel settlementHelperModel, IPartyMemberAccessModel partyMemberAccessModel, ICharacterSlotsModel characterSlotsModel, IClanBattleCharacterTeamModel clanBattleCharacterTeamModel)
		: base(0)
	{
	}

	protected override void Tick(ITick tick)
	{
	}

	private bool CheckPutCargo(int targetEntityId, int characterEntityId, CargoDescription cargo)
	{
		return false;
	}

	private bool HasEmptySlot(CargoInventoryModel cargoInventoryModel)
	{
		return false;
	}
}
