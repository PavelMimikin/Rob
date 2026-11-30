using Core;
using Core.Updater;
using Game.Battle.TargetHint;
using Game.Targets;
using Models.Models.BreakableCollider;

namespace Game.Battle.EntityModel.BreakableColliderSet
{
	public class BreakableColliderTargetHintUpdater : IStoppedUpdater
	{
		private readonly TargetHintObjectsModel _targetHintObjectsModel;

		private readonly ITargetObject _targetObject;

		private readonly BreakableColliderModel _breakableCollider;

		private bool _isVisible;

		public BreakableColliderTargetHintUpdater(TargetHintObjectsModel targetHintObjectsModel, ITargetObject targetObject, BreakableColliderModel breakableCollider, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		private void UpdateVisible(bool isVisible)
		{
		}

		public void Stop()
		{
		}
	}
}
