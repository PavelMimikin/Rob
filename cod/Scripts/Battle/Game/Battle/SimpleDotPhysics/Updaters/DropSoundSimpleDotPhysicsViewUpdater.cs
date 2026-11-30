using AK.Wwise;
using Core.Pool;
using Core.Updater;
using Game.Battle.SimpleDotPhysics.Models;
using Game.Global.SoundEmit;
using UnityEngine;

namespace Game.Battle.SimpleDotPhysics.Updaters
{
	public class DropSoundSimpleDotPhysicsViewUpdater : UpdaterPoolItem, IUpdater
	{
		private SleepStateSimpleDotPhysicsModel _sleepState;

		private SoundEmitter _soundEmitter;

		private Vector3 _parentPosition;

		private Event _dropEvent;

		public DropSoundSimpleDotPhysicsViewUpdater Init(SleepStateSimpleDotPhysicsModel sleepState, SoundEmitter soundEmitter, Vector3 parentPosition, Event dropEvent)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		protected override void OnUpdate()
		{
		}

		void IUpdater.Update()
		{
		}
	}
}
