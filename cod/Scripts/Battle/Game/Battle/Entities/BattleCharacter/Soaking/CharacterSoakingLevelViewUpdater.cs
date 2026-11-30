using System;
using Core;
using Game.Battle.EntityModel.BattleCharacter.Movement;
using Game.Battle.EntityModel.BattleCharacter.Views;
using Game.Battle.EntityModel.Water;
using Game.Global.SkinCenter.Customization.Views;
using Models.Models.BattleCharacter;
using Models.Models.BattleCharacterStateModel;
using UnityEngine;

namespace Game.Battle.Entities.BattleCharacter.Soaking
{
	public class CharacterSoakingLevelViewUpdater : LODUpdater
	{
		private const float _bodyDecreaseSpeed = 0.07f;

		private const float _headDecreaseSpeed = 0.25f;

		private const float _visibleOnDistance = 20f;

		private const float _visibleOnDistanceSqr = 400f;

		private readonly CharacterCustomizationView _customizationView;

		private readonly SoakingBoundsView _soakingBoundsView;

		private readonly IMovementModel _characterPosition;

		private readonly Transform _camera;

		private readonly WorldWaterZonesClientModel _waterZonesModel;

		private readonly IBattleCharacterStateModel _state;

		private readonly CharacterWaterZonesModel _characterWaterZonesModel;

		private float _currentBodySoaking;

		private float _currentHeadSoaking;

		private BattleCharacterState _oldState;

		private bool HasJustRespawned
		{
			get
			{
				return false;
			}
		}

		public CharacterSoakingLevelViewUpdater(BattleCharacterEntityView view, Transform camera, IMovementModel characterPosition, BattleCharacterModel characterModel, BattleModel battleModel, IRegisterDisposable registerDisposable, CharacterWaterZonesModel characterWaterZonesModel)
		{
		}

		protected override void InnerUpdate()
		{
		}

		protected override void InnerStart()
		{
		}

		protected override void InnerStop()
		{
		}

		private ValueTuple<float, float> GetTargetSoakingLevel(Vector3 cameraPosition)
		{
			return default(ValueTuple<float, float>);
		}

		private void MoveCurrentSoakingTowardsTarget(float targetBodySoaking, float targetHeadSoaking, ref float currentBodySoaking, ref float currentHeadSoaking)
		{
		}
	}
}
