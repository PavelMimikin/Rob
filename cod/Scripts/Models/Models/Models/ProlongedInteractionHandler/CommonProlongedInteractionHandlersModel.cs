using System;
using System.Collections.Generic;
using Models.Inventory.ItemActionsController;
using Models.Models.CharacterSlotsModel;
using Models.Models.ClanBattleCharacterTeamModel;
using Models.Models.Cop;
using Models.Models.CrouchStandUp;
using Models.Models.DropCargoModel;
using Models.Models.IPartyMemberAccessModel;
using Models.Models.InteractRaycast;
using Models.Models.LocationEventDataModel;
using Models.Models.PredictionExtraTime;
using Models.Models.SettlementBonus;
using Models.Models.SettlementHelperModel;
using Models.Models.WorldEntities;
using Models.Models.WorldInterruptModel;
using Models.References;
using Models.References.Input;
using Models.References.Location;

namespace Models.Models.ProlongedInteractionHandler
{
	public class CommonProlongedInteractionHandlersModel
	{
		private readonly Dictionary<MutuallyExclusiveProcessesDescription, ICommonProlongedInteractionHandlerModel> _handlersByProcess;

		private readonly Dictionary<UseEntityCommandDescription, ICommonProlongedInteractionHandlerModel> _handlersByCommand;

		public void Initialize(WorldEntitiesModel worldEntitiesModel, InteractRaycastModel interactRaycastModel, IWorldInterruptModel interruptModel, BattleModeDescription battleMode, CrouchStandUpModel crouchStandUpModel, ISettlementHelperModel settlementHelperModel, global::Models.Models.IPartyMemberAccessModel.IPartyMemberAccessModel partyMemberAccessModel, ICharacterSlotsModel occupiedCharacterSlotsModel, bool hasAccessEntities, bool hasHideObjects, ComputedLocationDescription computedLocation, bool hasPlot, bool isServer, bool canTakeCashLoot, IItemActionsController itemActionsController, SettlementBonusModel settlementBonusModel, IDropCargoModel dropCargoModel, IClanBattleCharacterTeamModel clanBattleCharacterTeamModel, PredictionExtraTimeModel predictionExtraTimeModel, IAssistingCopsFinderModel assistingCopsFinder, IRobberLocationEventModels robberLocationEventModels)
		{
		}

		public bool TryGet(MutuallyExclusiveProcessesDescription process, out ICommonProlongedInteractionHandlerModel handler)
		{
			handler = null;
			return false;
		}

		public ICommonProlongedInteractionHandlerModel Get(MutuallyExclusiveProcessesDescription process)
		{
			return null;
		}

		public bool TryGet(UseEntityCommandDescription command, out ICommonProlongedInteractionHandlerModel handler)
		{
			handler = null;
			return false;
		}

		private void AddProlongedHandler(bool condition, Func<CommonProlongedInteractionHandlerModel> build)
		{
		}
	}
}
