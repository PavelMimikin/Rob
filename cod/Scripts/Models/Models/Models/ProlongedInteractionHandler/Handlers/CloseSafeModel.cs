using System.Numerics;
using Framework.Core.Collections;
using Models.Models.BattleCharacter;
using Models.Models.KinematicObjectsController;
using Models.Models.SafeClosePanel;
using Models.Models.SafeDoor;
using Models.Models.WorldInterruptModel;
using Models.References;
using Models.References.Battle;
using Models.References.Input;

namespace Models.Models.ProlongedInteractionHandler.Handlers
{
	public class CloseSafeModel : CommonProlongedInteractionHandlerModel
	{
		private readonly ReadOnly.Dictionary<int, SafeDoorModel> _safeDoors;

		private readonly ReadOnly.Dictionary<int, SafeClosePanelModel> _safeClosePanels;

		private readonly ReadOnly.Dictionary<int, KinematicObjectsControllerModel> _kinematicObjectsControllers;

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

		public CloseSafeModel(ReadOnly.Dictionary<int, SafeDoorModel> safeDoors, ReadOnly.Dictionary<int, SafeClosePanelModel> safeClosePanels, ReadOnly.Dictionary<int, KinematicObjectsControllerModel> kinematicObjectsControllers, IWorldInterruptModel worldInterruptModel, bool isServer)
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
	}
}
