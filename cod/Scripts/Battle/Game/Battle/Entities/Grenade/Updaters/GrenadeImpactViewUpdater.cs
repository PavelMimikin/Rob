using AK.Wwise;
using Content;
using Core.Pool;
using Core.Updater;
using Game.Battle.Entities.Grenade.Models;
using Game.Battle.EntityModel.BattleCharacter.Movement;
using Game.Battle.ParticleUtility;
using Models.Models.Grenade;
using UnityEngine;

namespace Game.Battle.Entities.Grenade.Updaters
{
	public class GrenadeImpactViewUpdater : UpdaterPoolItem, IUpdater
	{
		private GrenadeCollisionPointModel _grenadeCollisionPointModel;

		private GrenadeDataInterpolationModel _dataInterpolationModel;

		private GrenadeViewDescriptions _grenadeViewDescriptions;

		private GrenadeViewDescription _grenadeViewDescription;

		private ClientGrenadeTriggerModel _grenadeTriggerModel;

		private ParticleSpawner _particleSpawner;

		private SetMovementModel _positionModel;

		private GameObject _soundEmitter;

		public GrenadeImpactViewUpdater Init(GrenadeModel grenade, GrenadeClientModel client, ParticleSpawner particleSpawner, GrenadeViewDescriptions grenadeViewDescriptions, GameObject soundEmitter)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		protected override void OnUpdate()
		{
		}

		private void PlayImpact(IComponentInstantiateContent<ParticleSystem> impactVfxTemplate, Event impactSfxEvent)
		{
		}

		void IUpdater.Update()
		{
		}
	}
}
