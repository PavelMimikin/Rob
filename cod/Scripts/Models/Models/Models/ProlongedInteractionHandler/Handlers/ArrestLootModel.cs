using System.Numerics;
using Framework.Core.Collections;
using Models.Models.BattleCharacter;
using Models.Models.Cargo;
using Models.Models.CargoExchanger;
using Models.Models.CashLootNode;
using Models.Models.LootModel;
using Models.Models.VehicleLootModel;
using Models.Models.WorldEntities;
using Models.Models.WorldInterruptModel;
using Models.References;
using Models.References.Battle;
using Models.References.Input;

namespace Models.Models.ProlongedInteractionHandler.Handlers
{
	public class ArrestLootModel : CommonProlongedInteractionHandlerModel
	{
		private readonly IWorldInterruptModel _worldInterruptModel;

		private readonly ReadOnly.Dictionary<int, CargoExchangerModel> _cargoExchangers;

		private readonly ReadOnly.Dictionary<int, CashLootNodeModel> _cashLootNodes;

		private readonly ReadOnly.Dictionary<int, ILootModel> _loots;

		private readonly ReadOnly.Dictionary<int, CargoModel> _cargos;

		private readonly ReadOnly.Dictionary<int, IVehicleLootModel> _vehicleLoots;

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

		public ArrestLootModel(WorldEntitiesModel worldEntitiesModel, IWorldInterruptModel worldInterruptModel)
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

		private bool CheckArrest(int entityId, out long time)
		{
			time = default(long);
			return false;
		}
	}
}
