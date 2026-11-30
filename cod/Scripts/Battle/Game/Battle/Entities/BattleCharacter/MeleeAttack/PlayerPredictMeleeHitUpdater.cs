using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using ClientCore.Time;
using Core.Updater;
using Framework.Core.Now;
using Game.Battle.Entities.Player.Models;
using Game.Battle.EntityModel.BattleCharacter.Crouch;
using Game.Battle.EntityModel.BattleCharacter.Hit;
using Game.Battle.EntityModel.BattleCharacter.Movement;
using Game.Battle.EntityModel.Player;
using Game.Global.Character;
using Models.Models.BattleCharacter;
using Models.Models.HitBoxes;
using Models.Models.MeleeAttack;
using Models.Models.PhysicsBodies;
using Models.Models.PhysicsScene;
using Models.Models.Raycast;
using Models.Models.SphereCast;
using Models.Physics.PhysicsBodies;
using Models.Physics.Utils;

namespace Game.Battle.Entities.BattleCharacter.MeleeAttack
{
	public class PlayerPredictMeleeHitUpdater : IUpdater
	{
		private readonly PhysicsSceneModel _physicsSceneModel;

		private readonly HitBoxesModel _hitBoxesModel;

		private readonly RaycastModel _raycastModel;

		private readonly SphereCastModel _sphereCastModel;

		private readonly MeleeAttackModel _meleeAttack;

		private readonly ClientImmunePopupModel _immuneModel;

		private readonly PredictHitsModel _predictHits;

		private readonly IMovementModel _movement;

		private readonly CharacterRotationModel _rotation;

		private readonly TimeModel _time;

		private readonly INow _now;

		private readonly CharacterCrouchModel _crouch;

		private readonly PhysicsBodyId _bodyId;

		private readonly PhysicsBodiesModel _bodies;

		private long _lastTs;

		private const bool _debugEnabled = false;

		public PlayerPredictMeleeHitUpdater(BattleModel battleModel, PlayerClientModel client, BattleCharacterModel server, PhysicsSceneModel physicsSceneModel, HitBoxesModel hitBoxesModel, RaycastModel raycastModel, SphereCastModel sphereCastModel, TimeModel time)
		{
		}

		public void Update()
		{
		}

		private void DrawDebugMeleeAttack([In][IsReadOnly] ref Vector3 castFrom, [In][IsReadOnly] ref Vector3 castDirection, float castLength, float castRadius, [In][IsReadOnly] ref Vector3 target, RaycastResult raycastResult)
		{
		}
	}
}
