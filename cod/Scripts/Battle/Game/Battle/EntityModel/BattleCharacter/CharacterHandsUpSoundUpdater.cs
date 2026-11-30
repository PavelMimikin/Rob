using AK.Wwise;
using Framework.Core.Now;
using Models.Models.Surrender;
using UnityEngine;

namespace Game.Battle.EntityModel.BattleCharacter
{
	public class CharacterHandsUpSoundUpdater : LODUpdater
	{
		private readonly SurrenderStateModel _surrenderStateModel;

		private readonly GameObject _soundEmitter;

		private readonly Event _soundEvent;

		private readonly INow _now;

		private bool _isActive;

		public CharacterHandsUpSoundUpdater(SurrenderStateModel surrenderStateModel, GameObject soundEmitter, Event soundEvent, INow now)
		{
		}

		protected override void InnerUpdate()
		{
		}

		private bool IsActiveSound()
		{
			return false;
		}

		protected override void InnerStart()
		{
		}

		protected override void InnerStop()
		{
		}
	}
}
