using Core.Pool;
using Core.Updater;
using Game.Battle.TargetHint;
using Game.Targets;
using Models.Models;

namespace Game.Battle.SettlementBuilder
{
	public class CargoWorkbenchSlotHintUpdater : UpdaterPoolItem, IUpdater
	{
		private TargetHintObjectsModel _targetHintObjectsModel;

		private ICargoWorkbenchSlotModel _slotModel;

		private ITargetObject _targetObject;

		private bool _isVisible;

		public CargoWorkbenchSlotHintUpdater Init(ICargoWorkbenchSlotModel slotModel, TargetHintObjectsModel targetHintObjectsModel, ITargetObject targetObject)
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
