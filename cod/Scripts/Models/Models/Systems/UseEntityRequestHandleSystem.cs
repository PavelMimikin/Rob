using System;
using System.Runtime.CompilerServices;
using Framework.Core.Collections;
using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.BreachEntity;
using Models.Models.BreakeColliderModel;
using Models.Models.CargoChargeWorkbench;
using Models.Models.CargoExchangeWorkbench;
using Models.Models.CargoExchanger;
using Models.Models.CargoOpenWorkbench;
using Models.Models.CargoProductionWorkbench;
using Models.Models.CharacterInterrupt;
using Models.Models.EnterLeaveVehicleRequest;
using Models.Models.IPartyMemberAccessModel;
using Models.Models.LocationDoor;
using Models.Models.OpenCloseRequest;
using Models.Models.PlotVehicleModel;
using Models.Models.PrimitiveModel;
using Models.Models.ProlongedInteractionHandler;
using Models.Models.Request;
using Models.Models.SettlementHelperModel;
using Models.Models.Shelving;
using Models.Models.Vehicle;
using Models.Models.WorldEntities;
using Models.Models.WorldInterruptModel;
using Models.References;
using Models.References.Battle;
using Models.References.Input;

namespace Models.Systems
{
	[TupleElementNames(new string[]
	{
		"id", "useEntityRequestModel", "role", "breakColliderModel", "putCargoInInventoryRequest", "cargoProductionWorkbenchInputRequest", "prolongedInteractionRequest", "interruptModel", null, null,
		null, null, null, null, null, null
	})]
	public class UseEntityRequestHandleSystem : System<ValueTuple<int, RequestModel<ValueTuple<UseEntityCommandDescription, int>>, IPrimitiveModel<PlayerRoleDescription>, BreakColliderModel, RequestModel<int>, RequestModel<ValueTuple<CargoProductionWorkbenchInputDescription, int>>, RequestModel<ValueTuple<ProlongedInteractionInputDescription, MutuallyExclusiveProcessesDescription, int>>, ValueTuple<CharacterInterruptModel>>>
	{
		private readonly ISettlementHelperModel _settlementHelperModel;

		private readonly IPartyMemberAccessModel _partyMemberAccessModel;

		private readonly BattleModeDescription _battleMode;

		private readonly WorldEntitiesModel _worldEntitiesModel;

		private readonly ReadOnly.Dictionary<int, OpenCloseRequestModel> _openCloseRequests;

		private readonly ReadOnly.Dictionary<int, EnterLeaveVehicleRequestModel> _enterLeaveVehicleRequests;

		private readonly ReadOnly.Dictionary<int, ShelvingModel> _shelvings;

		private readonly ReadOnly.Dictionary<int, CargoExchangerModel> _cargoExchangers;

		private readonly ReadOnly.Dictionary<int, BreachEntityModel> _breachEntities;

		private readonly ReadOnly.Dictionary<int, CargoOpenWorkbenchModel> _cargoOpenWorkbenches;

		private readonly ReadOnly.Dictionary<int, CargoExchangeWorkbenchModel> _cargoExchangeWorkbenches;

		private readonly ReadOnly.Dictionary<int, LocationDoorModel> _locationDoors;

		private readonly ReadOnly.Dictionary<int, VehicleModel> _vehicles;

		private readonly ReadOnly.Dictionary<int, IPlotVehicleModel> _plotVehicles;

		private readonly ReadOnly.Dictionary<int, CargoProductionWorkbenchModel> _cargoProductionWorkbenches;

		private readonly ReadOnly.Dictionary<int, CargoChargeWorkbenchModel> _cargoChargeWorkbenches;

		private readonly CommonProlongedInteractionHandlersModel _commonProlongedInteractionHandlers;

		private readonly IWorldInterruptModel _worldInterruptModel;

		public UseEntityRequestHandleSystem(WorldEntitiesModel worldEntitiesModel, ISettlementHelperModel settlementHelperModel, IPartyMemberAccessModel partyMemberAccessModel, BattleModeDescription battleMode, CommonProlongedInteractionHandlersModel commonProlongedInteractionHandlers, IWorldInterruptModel worldInterruptModel)
			: base(0)
		{
		}

		protected override void Tick(ITick tick)
		{
		}

		private OpenCloseInputDescription GetOpenCloseInput(UseEntityCommandDescription command)
		{
			return null;
		}

		private EnterLeaveVehicleInputDescription GetEnterLeaveVehicleInput(UseEntityCommandDescription command)
		{
			return null;
		}

		private bool CanOpenCloseEntity(int characterId, int useEntityId, out OpenCloseRequestModel openCloseRequestModel)
		{
			openCloseRequestModel = null;
			return false;
		}
	}
}
