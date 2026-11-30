using System;
using Core;
using Core.Updater;
using Game.Battle.EntityModel.BattleCharacter.Crouch;
using Game.Global.SkinCenter.Customization.Views;
using Models.Models.BattleCharacterStateModel;
using UnityEngine;

namespace Game.Battle.EntityModel.Player
{
	public class PlayerCrouchDitheringUpdater : IUpdater
	{
		private readonly CharacterCustomizationView _customizationView;

		private readonly CharacterCrouchModel _crouchModel;

		private readonly PlayerRotationInputModel _rotationInput;

		private readonly IBattleCharacterStateModel _stateModel;

		private readonly PlayerCameraViewDescriptions _playerCameraViewDescriptions;

		private readonly Action<Material> _enableDithering;

		private readonly Action<Material> _disableDithering;

		private bool _isDithering;

		private float _alpha;

		public PlayerCrouchDitheringUpdater(CharacterCustomizationView customizationView, CharacterCrouchModel crouchModel, PlayerRotationInputModel rotationInput, IBattleCharacterStateModel stateModel, PlayerCameraViewDescriptions playerCameraViewDescriptions, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		private float GetAlpha()
		{
			return 0f;
		}

		private void StopDithering()
		{
		}

		private void EnableDithering(Material material)
		{
		}

		private static void DisableDithering(Material material)
		{
		}
	}
}
