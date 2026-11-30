using System.Numerics;
using Framework.Core.Collections;
using Models.Models.BattleCharacter;
using Models.Models.BreachEntity;
using Models.Models.CopEquipBox;
using Models.Models.InteractEntity;
using Models.Models.Vehicle;
using Models.Models.WorldInterruptModel;
using Models.References;
using Models.References.Battle;
using Models.References.Input;

namespace Models.Models.ProlongedInteractionHandler.Handlers
{
	public class RefillEquipModel : CommonProlongedInteractionHandlerModel
	{
		private readonly ReadOnly.Dictionary<int, VehicleModel> _vehicles;

		private readonly ReadOnly.Dictionary<int, CopEquipBoxModel> _copEquipBoxes;

		private readonly ReadOnly.Dictionary<int, BreachEntityModel> _breachEntities;

		private readonly ReadOnly.Dictionary<int, IInteractEntityModel> _interactEntities;

		private readonly IWorldInterruptModel _worldInterruptModel;

		private readonly bool _isServer;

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

		public RefillEquipModel(ReadOnly.Dictionary<int, VehicleModel> vehicles, ReadOnly.Dictionary<int, CopEquipBoxModel> copEquipBoxes, ReadOnly.Dictionary<int, BreachEntityModel> breachEntities, ReadOnly.Dictionary<int, IInteractEntityModel> interactEntities, IWorldInterruptModel worldInterruptModel, bool isServer)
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

		private bool TryGetPosition(int entityId, out Vector3 position)
		{
			position = default(Vector3);
			return false;
		}
	}
}
