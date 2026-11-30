using Content.Disposable;
using Core.Pool;
using Core.Updater;
using Framework.Core.Now;
using Game.Battle.Entities.Grenade.Models;
using Game.Battle.Entities.Grenade.Views;
using Game.Battle.EntityModel.BattleCharacter.Movement;
using Game.Battle.ParticleUtility;
using Models.Models.Grenade;
using Models.References.Grenade;

namespace Game.Battle.Entities.Grenade.Updaters
{
	public class GrenadeSmokescreenUpdater : UpdaterPoolItem, IUpdater
	{
		private const float _millisecondsToSeconds = 0.001f;

		private const float _smokeMainFadeoutCompensation = 2f;

		private GrenadeDataInterpolationModel _grenadeDataInterpolationModel;

		private GrenadeViewDescriptions _grenadeViewDescriptions;

		private GrenadeViewDescription _grenadeViewDescription;

		private GrenadeDescription _grenadeDescription;

		private ParticleSpawner _particleSpawner;

		private IMovementModel _positionModel;

		private INow _now;

		private IDisposableContent<AerosolGrenadeVfxView> _smokescreen;

		private bool _isTriggered;

		public GrenadeSmokescreenUpdater Init(GrenadeModel server, GrenadeClientModel client, GrenadeViewDescriptions grenadeViewDescriptions, GrenadeViewDescription grenadeViewDescription, ParticleSpawner particleSpawner, INow now)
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
