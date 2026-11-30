using Core.Updater;
using Game.Battle.Entities.BattleCharacter.Shoot;
using Game.Battle.EntityModel.BattleCharacter.Weapon;
using UnityEngine;

namespace Game.Battle.EntityModel.Player.Weapon
{
	public class OpticsShootRecoilAnimationUpdater : IUpdater
	{
		private readonly CharacterFireModel _fireModel;

		private readonly RecoilAnimationData _recoilAnimationData;

		private readonly Transform _transform;

		private readonly PlayerRotationInputModel _rotationInputModel;

		private float _weight;

		public OpticsShootRecoilAnimationUpdater(CharacterFireModel fireModel, RecoilAnimationData recoilAnimationData, Transform transform, PlayerRotationInputModel rotationInputModel)
		{
		}

		public void Update()
		{
		}
	}
}
