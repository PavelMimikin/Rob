using Core;
using Core.Updater;
using Framework.Core.Now;
using Game.Battle.Markers;
using Models.Models.PlayerPingMark;
using UnityEngine;

namespace Game.Battle.EntityModel.Player
{
	public class PlayerPingMarkerSoundUpdater : IUpdater
	{
		private readonly PlayerPingMarkModel _pingMarkModel;

		private readonly INow _now;

		private readonly GameObject _soundEmitter;

		private readonly MarkerViewDescriptions _markerViewDescriptions;

		private long _oldTs;

		public PlayerPingMarkerSoundUpdater(PlayerPingMarkModel pingMarkModel, INow now, GameObject soundEmitter, MarkerViewDescriptions markerViewDescriptions, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}
	}
}
