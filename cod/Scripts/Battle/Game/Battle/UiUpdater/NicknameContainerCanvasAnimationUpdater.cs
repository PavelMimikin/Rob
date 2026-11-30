using Core.Updater;
using Utils.TweenAnimation;

namespace Game.Battle.UiUpdater
{
	public class NicknameContainerCanvasAnimationUpdater : IUpdater
	{
		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly TweenAnimation _animation;

		private bool _wasBlinded;

		public NicknameContainerCanvasAnimationUpdater(IBattleEntitiesModel battleEntitiesModel, TweenAnimation animation)
		{
		}

		public void Update()
		{
		}

		private bool IsBlinded()
		{
			return false;
		}
	}
}
