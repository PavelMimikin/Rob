using Core.Updater;
using Game.Global.Character;
using Models.Models.BattleCharacterStateModel;
using Models.Models.DesiredYaw;
using Models.Models.LookDirection;
using Models.Models.PrimitiveModel;
using Models.Models.TransformModel;

namespace Game.Battle.EntityModel.Player
{
	public class TeleportRotationUpdater : IUpdater
	{
		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly PlayerRotationInputModel _playerRotationInput;

		private PlayerEntityModel _player;

		private CharacterRotationModel _rotationModel;

		private ITransformModel _transform;

		private IPrimitiveModel<long> _teleportTs;

		private DesiredYawModel _desiredYawModel;

		private DesiredYawModel _desiredYawServerModel;

		private LookDirectionModel _lookDirection;

		private IBattleCharacterStateModel _stateModel;

		private long _lastTeleportTs;

		private BattleCharacterState _lastCharacterState;

		public TeleportRotationUpdater(IBattleEntitiesModel battleEntitiesModel, PlayerRotationInputModel playerRotationInput)
		{
		}

		public void Update()
		{
		}

		private void InitPlayerUpdaters()
		{
		}
	}
}
