using System.Numerics;
using Framework.Core.Collections;
using Models.Inventory.ItemActionsController;
using Models.Inventory.PickupLootObject;
using Models.Models.BattleCharacter;
using Models.Models.EquipAmmoModel;
using Models.Models.EquipSlotsDelays;
using Models.Models.EquipSlotsModel;
using Models.Models.InteractEntity;
using Models.Models.InventoryModel;
using Models.Models.LootNode;
using Models.Models.PocketsModel;
using Models.Models.WorldEntities;
using Models.Models.WorldInterruptModel;
using Models.References;
using Models.References.Battle;
using Models.References.Input;
using Models.References.Inventory;
using Models.References.LootNode;

namespace Models.Models.ProlongedInteractionHandler.Handlers
{
	public class TakeLootNodeModel : CommonProlongedInteractionHandlerModel
	{
		private readonly ReadOnly.Dictionary<int, LootNodeModel> _lootNodes;

		private readonly ReadOnly.Dictionary<int, IInteractEntityModel> _interactEntities;

		private readonly IItemActionsController _itemActionsController;

		private readonly IWorldInterruptModel _worldInterruptModel;

		private readonly PickupLootResult _pickupLootResult;

		private readonly PickupLootResult _checkPickupNextLootResult;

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

		public TakeLootNodeModel(WorldEntitiesModel worldEntitiesModel, IItemActionsController itemActionsController, IWorldInterruptModel worldInterruptModel)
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

		private bool TryGetItem(long now, IInventoryModel inventory, IEquipSlotsModel equipSlots, IPocketsModel pockets, IEquipAmmoModel equipAmmo, EquipSlotsDelaysModel equipSlotsDelays, InventoryItemDescription item, int count)
		{
			return false;
		}

		private bool CheckTakeLoot(IInventoryModel inventory, IEquipSlotsModel equipSlots, IPocketsModel pockets, LootNodeLootDescription lootNodeLootDescription)
		{
			return false;
		}

		private bool CheckTakeLoot(IInventoryModel inventory, IEquipSlotsModel equipSlots, IPocketsModel pockets, InventoryItemDescription item, int count)
		{
			return false;
		}
	}
}
