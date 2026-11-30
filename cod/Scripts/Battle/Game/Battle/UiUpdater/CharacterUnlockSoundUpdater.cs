using AK.Wwise;
using Core;
using Models.Models.PositionModel;
using Models.Models.PrimitiveModel;
using Models.Models.ProlongedInteraction;
using UnityEngine;

namespace Game.Battle.UiUpdater
{
	public class CharacterUnlockSoundUpdater : LODUpdater
	{
		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly BattleScreenContent _battleScreenContent;

		private readonly ProlongedInteractionModel _prolongedInteractionModel;

		private readonly IPrimitiveModel<bool> _isDeadModel;

		private readonly GameObject _soundEmitter;

		private readonly Event _soundEvent;

		private readonly IPositionModel _positionModel;

		private bool _isSoundPlaying;

		public CharacterUnlockSoundUpdater(IBattleEntitiesModel battleEntitiesModel, BattleScreenContent battleScreenContent, ProlongedInteractionModel prolongedInteractionModel, IPrimitiveModel<bool> isDeadModel, GameObject soundEmitter, Event soundEvent, IRegisterDisposable registerDisposable)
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
