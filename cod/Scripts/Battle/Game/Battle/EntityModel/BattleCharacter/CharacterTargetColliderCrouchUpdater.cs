using Core.Updater;
using Game.Battle.EntityModel.BattleCharacter.Crouch;
using Models.References.Character;
using UnityEngine;

namespace Game.Battle.EntityModel.BattleCharacter
{
	public class CharacterTargetColliderCrouchUpdater : IUpdater
	{
		private readonly CharacterCrouchModel _crouch;

		private readonly PhysicsCharacterConfig _physicsCharacterConfig;

		private readonly CapsuleCollider _targetCollider;

		public CharacterTargetColliderCrouchUpdater(CharacterCrouchModel crouch, PhysicsCharacterConfig physicsCharacterConfig, CapsuleCollider targetCollider)
		{
		}

		public void Update()
		{
		}
	}
}
