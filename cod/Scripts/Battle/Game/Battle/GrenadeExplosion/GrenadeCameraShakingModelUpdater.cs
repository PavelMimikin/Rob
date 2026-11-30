using Core;
using Core.Updater;
using Framework.Core.Now;
using Game.Battle.Entities.Grenade;
using Models.Models.Aiming;
using Models.Models.TransformModel;

namespace Game.Battle.GrenadeExplosion
{
	public class GrenadeCameraShakingModelUpdater : IUpdater
	{
		private readonly GrenadesExplosionsModel _grenadesExplosionsModel;

		private readonly ITransformModel _transformModel;

		private readonly GrenadeCameraShakingModel _grenadeCameraShakingModel;

		private readonly GrenadeViewDescriptions _grenadeViewDescriptions;

		private readonly AimingModel _aimingModel;

		private readonly INow _now;

		public GrenadeCameraShakingModelUpdater(GrenadesExplosionsModel grenadesExplosionsModel, ITransformModel transformModel, GrenadeCameraShakingModel grenadeCameraShakingModel, GrenadeViewDescriptions grenadeViewDescriptions, AimingModel aimingModel, INow now, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}
	}
}
