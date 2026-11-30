using AK.Wwise;
using Core;
using Models.Models.ArrestTarget;
using Models.Models.PrimitiveModel;
using UnityEngine;

namespace Game.Battle.EntityModel.BattleCharacter
{
	public class CharacterInterruptArrestingSoundUpdater : LODUpdater
	{
		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly ArrestTargetModel _arrestTargetModel;

		private readonly GameObject _soundEmitter;

		private readonly Event _soundEvent;

		private readonly IPrimitiveModel<bool> _isDeadModel;

		private bool _isSoundPlaying;

		public CharacterInterruptArrestingSoundUpdater(ArrestTargetModel arrestTargetModel, GameObject soundEmitter, Event soundEvent, IRegisterDisposable registerDisposable, IPrimitiveModel<bool> isDeadModel)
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

		private void StopSound()
		{
		}
	}
}
