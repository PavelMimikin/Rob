using System.Numerics;
using Framework.Core.Collections;
using Models.Models.BattleCharacter;
using Models.Models.Container;
using Models.Models.SafeDoor;
using Models.Models.WorldInterruptModel;
using Models.References;
using Models.References.Battle;
using Models.References.Input;
using Models.References.Safe;

namespace Models.Models.ProlongedInteractionHandler.Handlers
{
	public class RemoveDrillModel : CommonProlongedInteractionHandlerModel
	{
		private readonly ReadOnly.Dictionary<int, SafeDoorModel> _safeDoors;

		private readonly ReadOnly.Dictionary<int, ContainerModel> _containers;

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

		public RemoveDrillModel(ReadOnly.Dictionary<int, SafeDoorModel> safeDoors, ReadOnly.Dictionary<int, ContainerModel> containers, IWorldInterruptModel worldInterruptModel)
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

		private bool CheckRemove(int entityId, long now, out long time)
		{
			time = default(long);
			return false;
		}
	}
}
