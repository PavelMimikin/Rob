using System.Numerics;
using Models.Models.BattleCharacter;
using Models.Models.CheckTakeLootObject;
using Models.Models.InventoryModel;
using Models.Models.LootObjectModel;
using Models.Models.WorldEntities;
using Models.Models.WorldInterruptModel;
using Models.References;
using Models.References.Battle;
using Models.References.Input;

namespace Models.Models.ProlongedInteractionHandler.Handlers
{
	public class TakeLootObjectModel : CommonProlongedInteractionHandlerModel
	{
		private readonly WorldEntitiesModel _worldEntitiesModel;

		private readonly CheckTakeLootObjectModel _checkTakeLootObjectModel;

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

		public TakeLootObjectModel(WorldEntitiesModel worldEntitiesModel, CheckTakeLootObjectModel checkTakeLootObjectModel, IWorldInterruptModel worldInterruptModel)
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

		private bool TryGetLootObject(int entityId, long now, BattleCharacterModel characterModel, IInventoryModel inventoryModel, out ILootObjectModel lootObjectModel)
		{
			lootObjectModel = null;
			return false;
		}
	}
}
