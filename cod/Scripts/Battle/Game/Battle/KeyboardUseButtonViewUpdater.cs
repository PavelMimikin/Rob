using Core.Updater;
using Game.Battle.Target;
using Game.Battle.Use;

namespace Game.Battle
{
	public class KeyboardUseButtonViewUpdater : IUpdater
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

		public KeyboardUseButtonViewUpdater(PreferredTargetModel targetModel, UseView useView, IBattleEntitiesModel battleEntitiesModel)
		{
		}

		public void Update()
		{
		}
	}
}
