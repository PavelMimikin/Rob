using AK.Wwise;
using Core;
using Models.Models.PrimitiveModel;
using Models.Models.ProlongedInteraction;
using Models.Models.WorldEntities;
using UnityEngine;

namespace Game.Battle.UiUpdater
{
	public class CharacterGetAccessSoundUpdater : LODUpdater
	{
		private readonly WorldEntitiesModel _worldEntitiesModel;

		private readonly BattleScreenContent _battleScreenContent;

		private readonly ProlongedInteractionModel _prolongedInteractionModel;

		private readonly IPrimitiveModel<bool> _isDeadModel;

		private readonly GameObject _soundEmitter;

		private readonly Event _soundEvent;

		private bool _isSoundPlaying;

		public CharacterGetAccessSoundUpdater(WorldEntitiesModel worldEntitiesModel, BattleScreenContent battleScreenContent, ProlongedInteractionModel prolongedInteractionModel, IPrimitiveModel<bool> isDeadModel, GameObject soundEmitter, Event soundEvent, IRegisterDisposable registerDisposable)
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
