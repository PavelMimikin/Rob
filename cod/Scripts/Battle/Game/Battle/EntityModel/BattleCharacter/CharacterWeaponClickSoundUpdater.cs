using AK.Wwise;
using ClientCore.Time;
using Core;
using Framework.Core.Now;
using Models.Models.PrimitiveModel;
using UnityEngine;

namespace Game.Battle.EntityModel.BattleCharacter
{
	public class CharacterWeaponClickSoundUpdater : LODUpdater
	{
		private readonly IPrimitiveModel<int> _weaponClickTickIndex;

		private readonly TimeModel _time;

		private readonly INow _now;

		private readonly GameObject _soundEmitter;

		private readonly Event _soundEvent;

		private int _lastWeaponClickTickIndex;

		public CharacterWeaponClickSoundUpdater(IPrimitiveModel<int> weaponClickTickIndex, TimeModel time, INow now, GameObject soundEmitter, Event soundEvent, IRegisterDisposable registerDisposable)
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
