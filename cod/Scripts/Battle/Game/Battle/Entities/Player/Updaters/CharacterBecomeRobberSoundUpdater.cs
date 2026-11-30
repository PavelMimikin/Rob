using AK.Wwise;
using Core;
using Models.Models.BecomeRobber;
using UnityEngine;

namespace Game.Battle.Entities.Player.Updaters
{
	public class CharacterBecomeRobberSoundUpdater : LODUpdater
	{
		private readonly BecomeRobberModel _becomeRobberModel;

		private readonly GameObject _soundEmitter;

		private readonly Event _soundEvent;

		private bool _wasActive;

		public CharacterBecomeRobberSoundUpdater(BecomeRobberModel becomeRobberModel, GameObject soundEmitter, Event soundEvent, IRegisterDisposable registerDisposable)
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
