using Core.Updater;
using Game.Battle.Target;

namespace Game.Battle.Use
{
	public class TouchUseButtonViewUpdater : IUpdater
	{
		private readonly PreferredTargetModel _targetModel;

		private readonly UseView _useView;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private bool _isShowUseButton;

		private bool NeedShowButton
		{
			get
			{
				return false;
			}
		}

		public TouchUseButtonViewUpdater(PreferredTargetModel targetModel, UseView useView, IBattleEntitiesModel battleEntitiesModel)
		{
		}

		public void Update()
		{
		}
	}
}
