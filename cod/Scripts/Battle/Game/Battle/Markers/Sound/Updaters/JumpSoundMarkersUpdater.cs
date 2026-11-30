using Core;
using Game.Battle.EntityModel.BattleCharacter;
using Game.Battle.EntityModel.BattleCharacter.Views;
using Game.Global;
using Models.References.Character;
using UnityEngine;

namespace Game.Battle.Markers.Sound.Updaters
{
	public class JumpSoundMarkersUpdater : LODUpdater
	{
		private const float _fallDistanceThreshold = 0.01f;

		private readonly GlobalModel _globalModel;

		private readonly BattleModel _battleModel;

		private readonly SoundMarkersModel _soundMarkersModel;

		private readonly BattleCharacterEntityModel _characterModel;

		private readonly SoundMarkerDescription _soundMarkerDescription;

		private readonly Transform _rootTransform;

		private readonly SoundMarkerModel _soundMarkerModel;

		private CharacterControllerStateDescription _controllerState;

		private float _startFallingY;

		public JumpSoundMarkersUpdater(GlobalModel globalModel, BattleModel battleModel, BattleCharacterEntityModel characterModel, SoundMarkerViewDescriptions soundMarkerViewDescriptions, BattleCharacterEntityView view, IRegisterDisposable registerDisposable)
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

		private void HandleJump(CharacterControllerStateDescription previousState, CharacterControllerStateDescription currentState)
		{
		}

		private void HandleGrounding(CharacterControllerStateDescription previousState, CharacterControllerStateDescription currentState)
		{
		}
	}
}
