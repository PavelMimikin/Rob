using System.Numerics;
using Framework.Core.Collections;
using Models.Models.BattleCharacter;
using Models.Models.CharacterSlotsModel;
using Models.Models.Container;
using Models.Models.InventoryModel;
using Models.Models.KinematicObjectsController;
using Models.Models.SafeDoor;
using Models.Models.WorldInterruptModel;
using Models.References;
using Models.References.Battle;
using Models.References.Input;
using Models.References.Safe;

namespace Models.Models.ProlongedInteractionHandler.Handlers
{
	public class SetDrillModel : CommonProlongedInteractionHandlerModel
	{
		private readonly ReadOnly.Dictionary<int, SafeDoorModel> _safeDoors;

		private readonly ReadOnly.Dictionary<int, ContainerModel> _containers;

		private readonly ReadOnly.Dictionary<int, KinematicObjectsControllerModel> _kinematicObjectsControllers;

		private readonly ICharacterSlotsModel _characterSlotsModel;

		private readonly IWorldInterruptModel _worldInterruptModel;

		private readonly UnlockSafeDoorConfig _unlockSafeDoorConfig;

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

		public SetDrillModel(ReadOnly.Dictionary<int, SafeDoorModel> safeDoors, ReadOnly.Dictionary<int, ContainerModel> containers, ReadOnly.Dictionary<int, KinematicObjectsControllerModel> kinematicObjectsControllers, ICharacterSlotsModel characterSlotsModel, IWorldInterruptModel worldInterruptModel)
		{
		}

		public override bool CheckInteractionStart(UseEntityCommandDescription command, int useEntityId, PlayerRoleDescription playerRole)
		{
			return false;
		}

		public override bool TryFinishPrediction(long now, BattleCharacterModel characterModel)
		{
			return false;
		}

		public override void HandelRequest(long now, int entityId, ProlongedInteractionInputDescription prolongedInteractionInput, BattleCharacterModel characterModel)
		{
		}

		public override bool TryGetTargetPosition(int entityId, out Vector3 position)
		{
			position = default(Vector3);
			return false;
		}

		private bool CheckSet(int entityId, long now, IInventoryModel inventoryModel, out long time)
		{
			time = default(long);
			return false;
		}
	}
}
