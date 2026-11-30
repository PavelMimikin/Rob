using Core.Updater;
using Game.Battle.Ui;
using Utils.UiState;

namespace Game.Battle
{
	public class DisableActionUiUpdater : IUpdater
	{
		private const int ActiveGroup = 0;

		private const int InactiveGroup = 1;

		private readonly StateGroup _rechargeButtonStateGroup;

		private readonly StateGroup _shotButtonState;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		public DisableActionUiUpdater(TouchUiView touchUiView, IBattleEntitiesModel battleEntitiesModel)
		{
		}

		public void Update()
		{
		}
	}
}
