using Core.Updater;
using Game.Battle.Entities.BattleCharacter.Shoot;
using Game.Battle.EntityModel.Player;
using Game.Battle.Equipment.Weapon;
using Models.Models.WeaponModel;
using Models.References.Weapon;
using UnityEngine;

namespace Game.Battle.Entities.Player.Recoil
{
	public class SpriteRecoilModelUpdater : IUpdater
	{
		private const float DefaultDecaySpeed = 5f;

		private readonly IWeaponModel _weapon;

		private readonly CharacterFireModel _fireModel;

		private readonly WeaponViewDescriptions _weapons;

		private readonly PlayerRotationInputModel _rotationInput;

		private readonly RecoilModel _recoilModel;

		private Vector2 _targetRecoil;

		private Vector2 _random;

		private Vector2 _currentRecoil;

		private Vector2 _attackStartRecoil;

		private float _decayTs;

		private float _attackStartTime;

		private float _attackDuration;

		private bool _isAttacking;

		private int _indexShot;

		public SpriteRecoilModelUpdater(IWeaponModel weapon, CharacterFireModel fireModel, WeaponViewDescriptions weapons, PlayerRotationInputModel rotationInput, RecoilModel recoilModel)
		{
		}

		public void Update()
		{
		}

		private Vector2 GetNextRecoil(Vector2 targetRecoil)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector2);
		}

		private void RecoilCompensation(ref Vector2 previousRecoil)
		{
		}

		private void CompensateRecoilAxis(float inputDelta, ref float targetRecoil, ref float currentRecoil, ref float attackStartRecoil, ref float previousRecoil)
		{
		}

		private void RecoilOverextension()
		{
		}

		private SpriteRecoilViewDescription GetRecoil(WeaponDescription weapon)
		{
			return null;
		}

		private void RecoilInflation()
		{
		}

		private void RecoilDecay()
		{
		}
	}
}
