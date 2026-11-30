using System;
using System.Runtime.CompilerServices;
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

namespace Models.Systems
{
	[TupleElementNames(new string[] { "id", "request", "cargo", "validationModel", null, null })]
	public class PredictCargoProductionWorkbenchInputSystem : System<ValueTuple<int, RequestModel<ValueTuple<CargoProductionWorkbenchInputDescription, int>>, CharacterCargoModel, CharacterValidationModel>>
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
}
