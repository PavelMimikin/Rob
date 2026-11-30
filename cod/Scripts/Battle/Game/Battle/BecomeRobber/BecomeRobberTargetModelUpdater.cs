using Core;
using Core.Updater;
using Game.Targets;
using Models.Models.BecomeRobber;

namespace Game.Battle.BecomeRobber
{
	public class BecomeRobberTargetModelUpdater : IUpdater
	{
		private readonly TargetModel _targetModel;

		private readonly BecomeRobberModel _becomeRobberModel;

		private bool _isActive;

		public BecomeRobberTargetModelUpdater(TargetModel targetModel, BecomeRobberModel becomeRobberModel, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}
	}
}
