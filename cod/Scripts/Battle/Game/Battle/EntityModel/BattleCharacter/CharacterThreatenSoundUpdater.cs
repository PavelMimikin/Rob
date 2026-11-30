using AK.Wwise;
using Core;
using Models.Models.PrimitiveModel;
using UnityEngine;

namespace Game.Battle.EntityModel.BattleCharacter
{
	public class CharacterThreatenSoundUpdater : LODUpdater
	{
		private readonly IPrimitiveModel<long> _threatenTs;

		private readonly GameObject _soundEmitter;

		private readonly Event _soundEvent;

		private readonly IRegisterDisposable _registerDisposable;

		private long _lastTs;

		public CharacterThreatenSoundUpdater(IPrimitiveModel<long> threatenTs, GameObject soundEmitter, Event soundEvent, IRegisterDisposable registerDisposable)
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
