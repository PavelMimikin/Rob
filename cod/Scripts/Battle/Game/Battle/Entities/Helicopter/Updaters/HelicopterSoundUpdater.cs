using Core;
using Core.Updater;
using Game.Battle.EntityModel.Helicopter;
using Game.Battle.EntityModel.Helicopter.Models;
using UnityEngine;

namespace Game.Battle.Entities.Helicopter.Updaters
{
	public class HelicopterSoundUpdater : IUpdater
	{
		private const float Eps = 0.01f;

		private readonly HelicopterEntityModel _model;

		private readonly HelicopterViewDescriptions _viewDescriptions;

		private readonly GameObject _soundEmitter;

		private bool _enginePosted;

		private bool _hasDriver;

		public HelicopterSoundUpdater(HelicopterEntityModel model, HelicopterViewDescriptions viewDescriptions, GameObject soundEmitter, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		private bool HasDriver()
		{
			return false;
		}

		private void StartEngine()
		{
		}

		private void Dispose()
		{
		}
	}
}
