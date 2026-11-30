using Core;
using Core.Updater;
using Framework.Core.Now;
using Game.Battle.EntityModel.PointOfInterest.Models;
using Game.Battle.TargetHint;
using Game.Targets;

namespace Game.Battle.EntityModel.PointOfInterest
{
	public class PointOfInterestTargetHintVisibleUpdater : IStoppedUpdater
	{
		private readonly ITargetObject _targetObject;

		private readonly PointOfInterestEntityModel _entityModel;

		private readonly INow _now;

		private readonly TargetHintObjectsModel _targetHintObjectsModel;

		private bool _shouldBeAdded;

		public PointOfInterestTargetHintVisibleUpdater(BattleModel battleModel, ITargetObject targetObject, PointOfInterestEntityModel entityModel, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		public void Stop()
		{
		}

		private void UpdateVisible(bool shouldBeAdded)
		{
		}
	}
}
