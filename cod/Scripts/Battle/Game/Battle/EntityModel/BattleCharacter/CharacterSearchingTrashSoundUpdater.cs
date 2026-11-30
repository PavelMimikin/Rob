using AK.Wwise;
using Core;
using Framework.Core.Now;
using Models.Models.PrimitiveModel;
using Models.Models.ProlongedInteraction;
using Models.References.Battle;
using UnityEngine;

namespace Game.Battle.EntityModel.BattleCharacter
{
	public class CharacterSearchingTrashSoundUpdater : LODUpdater
	{
		private readonly ProlongedInteractionModel _prolongedInteractionModel;

		private readonly IPrimitiveModel<PlayerRoleDescription> _role;

		private readonly GameObject _soundEmitter;

		private readonly Event _soundEvent;

		private readonly Event _finishSoundEvent;

		private readonly INow _now;

		private bool _isActive;

		private long _endTs;

		public CharacterSearchingTrashSoundUpdater(ProlongedInteractionModel prolongedInteractionModel, IPrimitiveModel<PlayerRoleDescription> role, GameObject soundEmitter, Event soundEvent, Event finishSoundEvent, INow now, IRegisterDisposable registerDisposable)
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
