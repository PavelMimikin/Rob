using Core.Updater;
using Game.Global.Ui.SideMenu.Dialog;

namespace Game.Battle.UiUpdater
{
	public class SideMenuButtonsInteractionModelUpdater : IUpdater
	{
		private readonly SideMenuDialogScreenModel _dialogModel;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		public SideMenuButtonsInteractionModelUpdater(SideMenuDialogScreenModel dialogModel, IBattleEntitiesModel battleEntitiesModel)
		{
		}

		public void Update()
		{
		}
	}
}
