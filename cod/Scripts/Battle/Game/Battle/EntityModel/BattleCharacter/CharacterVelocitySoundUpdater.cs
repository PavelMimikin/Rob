using AK.Wwise;
using Game.Battle.EntityModel.BattleCharacter.Movement;
using Models.Models.BattleCharacterStateModel;
using Models.Models.Knockdown;
using UnityEngine;

namespace Game.Battle.EntityModel.BattleCharacter
{
	public class CharacterVelocitySoundUpdater : LODUpdater
	{
		private readonly CharacterRelativeVelocityModel _relativeVelocity;

		private readonly RTPC _velocityRTPC;

		private readonly GameObject _soundEmitter;

		private readonly IBattleCharacterStateModel _stateModel;

		private readonly KnockdownModel _knockdownModel;

		private float _velocity;

		public CharacterVelocitySoundUpdater(CharacterRelativeVelocityModel relativeVelocity, GameObject soundEmitter, RTPC velocityRTPC, IBattleCharacterStateModel stateModel, KnockdownModel knockdownModel)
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
	}
}
