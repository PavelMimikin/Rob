using AK.Wwise;
using Core.Pool;
using Core.Updater;
using UnityEngine;

namespace Game.Battle.Entities.BattleCharacter.Updaters
{
	public class BattleAwareObjectInRoomSwitchSoundUpdater : UpdaterPoolItem, IUpdater
	{
		private AkRoomAwareObject _roomVisitor;

		private GameObject _soundEmitter;

		private Switch _insideRoomSwitch;

		private Switch _outsideRoomSwitch;

		private bool _inRoom;

		public BattleAwareObjectInRoomSwitchSoundUpdater Init(AkRoomAwareObject roomVisitor, GameObject soundEmitter, Switch insideRoomSwitch, Switch outsideRoomSwitch)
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
