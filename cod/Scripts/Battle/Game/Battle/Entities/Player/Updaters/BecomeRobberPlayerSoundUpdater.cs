using Core;
using Core.Updater;
using Game.Battle.EntityModel.BattleCharacter;
using Models.Models.BecomeRobber;
using UnityEngine;

namespace Game.Battle.Entities.Player.Updaters
{
	public class BecomeRobberPlayerSoundUpdater : IUpdater
	{
		private readonly BecomeRobberModel _becomeRobberModel;

		private readonly GameObject _soundEmitter;

		private readonly BattleCharacterViewDescription _battleCharacterViewDescription;

		private bool _wasActive;

		public BecomeRobberPlayerSoundUpdater(BecomeRobberModel becomeRobberModel, GameObject soundEmitter, BattleCharacterViewDescription battleCharacterViewDescription, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}
	}
}
