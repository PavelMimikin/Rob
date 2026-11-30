using AK.Wwise;
using Core;
using Core.Updater;
using UnityEngine;

namespace Game.Battle
{
	public class AmbienceUpdater : IUpdater
	{
		private readonly Event _locationAmbience;

		private readonly GameObject _gameObject;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly Transform _transform;

		public AmbienceUpdater(Event locationAmbience, GameObject gameObject, Switch locationSwitch, IBattleEntitiesModel battleEntitiesModel, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		private void Dispose()
		{
		}
	}
}
