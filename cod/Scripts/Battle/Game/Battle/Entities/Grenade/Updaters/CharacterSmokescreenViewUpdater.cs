using Core;
using Core.Updater;
using Game.Battle.Entities.Grenade.Models;
using UnityEngine;

namespace Game.Battle.Entities.Grenade.Updaters
{
	public class CharacterSmokescreenViewUpdater : IUpdater
	{
		private readonly CharacterInSmokescreenModel _smokescreen;

		private readonly Camera _camera;

		private float _smokeLevel;

		public CharacterSmokescreenViewUpdater(CharacterInSmokescreenModel smokescreen, Camera camera, IRegisterDisposable disposable)
		{
		}

		public void Update()
		{
		}
	}
}
