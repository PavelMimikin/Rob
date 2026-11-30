using Core.Pool;
using Core.Updater;
using Game.Battle.TargetHint;
using Game.Targets;
using Models.Models.BuildingCargoModel;

namespace Game.Battle.Entities.Building.Updaters
{
	public class BuildingCargoTargetHintUpdater : UpdaterPoolItem, IStoppedUpdater
	{
		private TargetHintObjectsModel _targetHintObjectsModel;

		private IBuildingCargoModel _cargoModel;

		private ITargetObject _targetObject;

		private bool _isVisible;

		public BuildingCargoTargetHintUpdater Init(TargetHintObjectsModel targetHintObjectsModel, IBuildingCargoModel cargoModel, ITargetObject targetObject)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		protected override void OnUpdate()
		{
		}

		private void UpdateVisible(bool isVisible)
		{
		}

		public void Stop()
		{
		}

		void IStoppedUpdater.Update()
		{
		}
	}
}
