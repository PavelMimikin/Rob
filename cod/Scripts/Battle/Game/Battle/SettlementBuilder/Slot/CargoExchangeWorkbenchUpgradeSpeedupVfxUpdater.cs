using Content;
using Content.Disposable;
using Core;
using Core.Updater;
using Framework.Core.Now;
using Models.Models.CargoExchangeWorkbench;
using UnityEngine;

namespace Game.Battle.SettlementBuilder.Slot
{
	public class CargoExchangeWorkbenchUpgradeSpeedupVfxUpdater : IUpdater
	{
		private readonly CargoExchangeWorkbenchModel _model;

		private readonly IDisposableContent<ParticleSystem> _vfx;

		private readonly INow _now;

		private bool _exchanging;

		public CargoExchangeWorkbenchUpgradeSpeedupVfxUpdater(CargoExchangeWorkbenchModel model, IComponentInstantiateContent<ParticleSystem> particleTemplate, Transform parent, INow now, IRegisterDisposable disposable)
		{
		}

		public void Update()
		{
		}
	}
}
