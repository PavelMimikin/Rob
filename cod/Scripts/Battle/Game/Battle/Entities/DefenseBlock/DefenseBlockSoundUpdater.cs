using Content;
using Core;
using Core.Updater;
using Framework.Core.Now;
using Game.Battle.Entities.Plot.DefenseBlock;
using Game.Global.SoundEmit;
using Models.Models.DefenseBlock;
using UnityEngine;

namespace Game.Battle.Entities.DefenseBlock
{
	public class DefenseBlockSoundUpdater : IUpdater
	{
		private readonly DefenseBlockPublicModel _defenseBlockPublicModel;

		private readonly DefenseBlockViewDescriptions _defenseBlockViewDescriptions;

		private readonly INow _now;

		private readonly SoundEmitterView _soundEmitterView;

		private long _raidLockTs;

		private bool _isDefenseActive;

		private bool _isRaided;

		private bool _isPartiallyRaided;

		public DefenseBlockSoundUpdater(BattleModel battleModel, DefenseBlockPublicModel defenseBlockPublicModel, Transform viewTransform, DefenseBlockViewDescriptions defenseBlockViewDescriptions, IComponentInstantiateContent<SoundEmitterView> soundEmitterContent, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}
	}
}
