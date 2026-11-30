using Content;
using Content.Disposable;
using Core.Pool;
using Core.Updater;
using Framework.Core.Now;
using Game.Battle.Entities.Cargo.Views;
using Game.Battle.EntityModel.Cargo;
using Models.Models;

namespace Game.Battle.SettlementBuilder
{
	public class CargoWorkbenchCargoBreakVfxUpdater : UpdaterPoolItem, IUpdater
	{
		private ICargoWorkbenchSlotModel _slot;

		private INow _now;

		private IDisposableContent<CargoBreakVfxView> _vfx;

		private CargoView _cargoView;

		private bool _isBreaking;

		public CargoWorkbenchCargoBreakVfxUpdater Init(ICargoWorkbenchSlotModel slot, IComponentInstantiateContent<CargoBreakVfxView> vfxTemplate, CargoView cargoView, INow now)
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
