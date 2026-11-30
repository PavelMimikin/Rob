using AK.Wwise;
using Game.Battle.ContactType;
using Game.Battle.EntityModel.BattleCharacter.Movement;
using Game.Battle.EntityModel.Water;
using Models.Models.BattleCharacter;
using Models.Models.Crouch;
using Models.Models.Knockout;
using Models.Models.PrimitiveModel;
using UnityEngine;

namespace Game.Battle.EntityModel.BattleCharacter.SoundHandling
{
	public class CharacterSwitchSoundUpdater : LODUpdater
	{
		private readonly CharacterRelativeVelocityModel _velocityModel;

		private readonly SetMovementModel _setMovement;

		private readonly BattleCharacterModel _serverModel;

		private readonly GameObject _soundEmitter;

		private readonly IPrimitiveModel<bool> _isSprintingModel;

		private readonly CrouchModel _crouchModel;

		private readonly KnockoutModel _knockoutModel;

		private readonly GameObject _footstepSoundEmitter;

		private readonly BattleCharacterViewDescription _battleCharacterViewDescription;

		private readonly SurfaceTypeViewDescriptions _surfaceTypeViewDescriptions;

		private readonly WorldWaterZonesClientModel _waterZonesModel;

		private readonly bool _hasWaterZones;

		private Switch _moveTypeSwitch;

		private byte _surfaceType;

		public CharacterSwitchSoundUpdater(CharacterClientModel clientModel, BattleCharacterModel serverModel, GameObject soundEmitter, GameObject footstepSoundEmitter, BattleCharacterViewDescription battleCharacterViewDescription, SurfaceTypeViewDescriptions surfaceTypeViewDescriptions, WorldWaterZonesClientModel waterZonesModel, bool hasWaterZones)
		{
		}

		protected override void InnerUpdate()
		{
		}

		private void SetSwitchInSoundEmitter(byte surfaceType)
		{
		}

		protected override void InnerStart()
		{
		}

		protected override void InnerStop()
		{
		}

		private Switch GetMoveTypeSwitch()
		{
			return null;
		}
	}
}
