using AK.Wwise;
using Core;
using Framework.Core.Now;
using Models.Models.Revival;
using UnityEngine;

namespace Game.Battle.EntityModel.Player
{
	public class CharacterReviveSoundUpdater : LODUpdater
	{
		private readonly RevivalModel _revivalModel;

		private readonly INow _now;

		private readonly GameObject _soundEmitter;

		private readonly Event _soundEvent;

		private long _lastReviveEndTs;

		public CharacterReviveSoundUpdater(RevivalModel revivalModel, INow now, GameObject soundEmitter, IRegisterDisposable registerDisposable, Event soundEvent)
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
