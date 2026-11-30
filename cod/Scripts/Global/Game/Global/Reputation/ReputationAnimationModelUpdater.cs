using Core.Updater;
using Game.Global.CustomizeScene;

namespace Game.Global.Reputation
{
	public class ReputationAnimationModelUpdater : IUpdater
	{
		private const int _animationCooldown = 20;

		private static readonly int[] _animationActionIndexes;

		private readonly ReputationDialogModel _dialogModel;

		private readonly ReputationViewModel _viewModel;

		private readonly AnimationModel _animationModel;

		public ReputationAnimationModelUpdater(ReputationDialogModel dialogModel, ReputationViewModel viewModel)
		{
		}

		public void Update()
		{
		}
	}
}
