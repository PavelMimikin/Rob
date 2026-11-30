using System.Numerics;
using Framework.Core.Collections;
using Models.Models.BattleCharacter;
using Models.Models.CargoExchanger;
using Models.Models.CashLootNode;
using Models.Models.CharacterLaundering;
using Models.Models.CharacterValidation;
using Models.Models.InteractEntity;
using Models.Models.InventoryModel;
using Models.Models.MoneyWorkbenchModel;
using Models.Models.Plot;
using Models.Models.PositionModel;
using Models.Models.ProlongedInteraction;
using Models.Models.SettlementCash;
using Models.Models.Vip;
using Models.Models.WorldInterruptModel;
using Models.References;
using Models.References.Battle;
using Models.References.CharacterLaundering;
using Models.References.Input;

namespace Models.Models.ProlongedInteractionHandler.Handlers
{
	public class TakeCashModel : CommonProlongedInteractionHandlerModel
	{
		private readonly ReadOnly.Dictionary<int, IMoneyWorkbenchModel> _moneyWorkbenches;

		private readonly ReadOnly.Dictionary<PlotSlotDescription, PlotModel> _slotPlotModels;

		private readonly ReadOnly.Dictionary<int, PlotSlotDescription> _plotSlotByEntity;

		private readonly ReadOnly.Dictionary<int, CargoExchangerModel> _cargoExchangers;

		private readonly ReadOnly.Dictionary<int, SettlementCashModel> _settlementCashModels;

		private readonly ReadOnly.Dictionary<int, CashLootNodeModel> _cashLootNodes;

		private readonly ReadOnly.Dictionary<int, IInteractEntityModel> _interactEntities;

		private readonly ReadOnly.Dictionary<int, LocationCharacterLaunderingDescription> _characterLaunderers;

		private readonly IWorldInterruptModel _worldInterruptModel;

		public override MutuallyExclusiveProcessesDescription Process
		{
			get
			{
				return null;
			}
		}

		internal override UseEntityCommandDescription StartCommand
		{
			get
			{
				return null;
			}
		}

		internal override UseEntityCommandDescription StopCommand
		{
			get
			{
				return null;
			}
		}

		public TakeCashModel(ReadOnly.Dictionary<int, IMoneyWorkbenchModel> moneyWorkbenches, ReadOnly.Dictionary<PlotSlotDescription, PlotModel> slotPlotModels, ReadOnly.Dictionary<int, PlotSlotDescription> plotSlotByEntity, ReadOnly.Dictionary<int, CargoExchangerModel> cargoExchangers, ReadOnly.Dictionary<int, SettlementCashModel> settlementCashModels, ReadOnly.Dictionary<int, CashLootNodeModel> cashLootNodes, ReadOnly.Dictionary<int, IInteractEntityModel> interactEntities, ReadOnly.Dictionary<int, LocationCharacterLaunderingDescription> characterLaunderers, IWorldInterruptModel worldInterruptModel)
		{
		}

		public override bool CheckInteractionStart(UseEntityCommandDescription command, int useEntityId, PlayerRoleDescription playerRole)
		{
			return false;
		}

		public override void HandelRequest(long now, int entityId, ProlongedInteractionInputDescription prolongedInteractionInput, BattleCharacterModel characterModel)
		{
		}

		public override bool TryFinishPrediction(long now, BattleCharacterModel characterModel)
		{
			return false;
		}

		public override bool TryGetTargetPosition(int entityId, out Vector3 position)
		{
			position = default(Vector3);
			return false;
		}

		private bool FinishTake(ProlongedInteractionModel prolongedInteractionModel, IInventoryModel inventoryModel, long now, CharacterLaunderingModel characterLaunderingModel, VipModel vipModel)
		{
			return false;
		}

		private bool FinishTakeCargoExchanger(long now, CargoExchangerModel cargoExchangerModel, IInventoryModel inventoryModel, ProlongedInteractionModel prolongedInteractionModel)
		{
			return false;
		}

		private bool FinishTakeMoneyWorkbench(long now, IInventoryModel inventoryModel, IMoneyWorkbenchModel moneyWorkbenchModel, ProlongedInteractionModel prolongedInteractionModel)
		{
			return false;
		}

		private bool FinishTakeSettlementCash(long now, SettlementCashModel settlementCashModel, IInventoryModel inventoryModel, ProlongedInteractionModel prolongedInteractionModel)
		{
			return false;
		}

		private bool FinishTakeCashLootNode(long now, CashLootNodeModel cashLootNodeModel, IInventoryModel inventoryModel, ProlongedInteractionModel prolongedInteractionModel)
		{
			return false;
		}

		private bool FinishTakeCharacterLaundering(long now, CharacterLaunderingModel characterLaunderingModel, VipModel vipModel, IInventoryModel inventoryModel, ProlongedInteractionModel prolongedInteractionModel)
		{
			return false;
		}

		private bool IsStop(long now, CharacterValidationModel validationModel, IPositionModel positionModel, CharacterLaunderingModel characterLaunderingModel, int entityId)
		{
			return false;
		}
	}
}
