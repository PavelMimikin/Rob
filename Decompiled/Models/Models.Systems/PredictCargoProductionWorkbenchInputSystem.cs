using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.CargoProductionWorkbench;
using Models.Models.CharacterCargo;
using Models.Models.CharacterValidation;
using Models.Models.IPartyMemberAccessModel;
using Models.Models.Request;
using Models.Models.SettlementHelperModel;
using Models.Models.WorldEntities;
using Models.References.Input;

namespace Models.Systems;

public class PredictCargoProductionWorkbenchInputSystem : System<(int id, RequestModel<(CargoProductionWorkbenchInputDescription, int)> request, CharacterCargoModel cargo, CharacterValidationModel validationModel)>
{
	private readonly WorldEntitiesModel _worldEntitiesModel;

	private readonly ISettlementHelperModel _settlementHelperModel;

	private readonly IPartyMemberAccessModel _partyMemberAccessModel;

	public PredictCargoProductionWorkbenchInputSystem(WorldEntitiesModel worldEntitiesModel, ISettlementHelperModel settlementHelperModel, IPartyMemberAccessModel partyMemberAccessModel)
		: base(0)
	{
	}

	protected override void Tick(ITick tick)
	{
	}

	private void SetRecipeFromCargo(int characterEntityId, CargoProductionWorkbenchModel workbench, CharacterCargoModel cargo)
	{
	}

	private void UnsetRecipe()
	{
	}
}
