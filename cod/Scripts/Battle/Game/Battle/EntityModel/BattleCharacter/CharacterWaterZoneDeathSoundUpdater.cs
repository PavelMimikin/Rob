using AK.Wwise;
using Game.Battle.EntityModel.Water;
using Models.Models.BattleCharacterStateModel;
using Models.Models.TransformModel;
using UnityEngine;

namespace Game.Battle.EntityModel.BattleCharacter
{
	public class CharacterWaterZoneDeathSoundUpdater : LODUpdater
	{
		private readonly ITransformModel _transformModel;

		private readonly IBattleCharacterStateModel _stateModel;

		private readonly BattleModel _battleModel;

		private readonly WorldWaterZonesClientModel _waterZones;

		private readonly GameObject _soundEmitter;

		private readonly Event _soundEvent;

		private BattleCharacterState _state;

		public CharacterWaterZoneDeathSoundUpdater(ITransformModel transformModel, IBattleCharacterStateModel stateModel, BattleModel battleModel, GameObject soundEmitter, Event soundEvent)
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

		private bool InnerWater()
		{
			return false;
		}
	}
}
